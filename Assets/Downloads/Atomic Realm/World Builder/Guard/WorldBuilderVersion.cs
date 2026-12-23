using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;

namespace AtomicRealm.WorldBuilder.Guard
{
    /// <summary>
    /// Reads the small JSON files the guard and the version check rely on, without depending on any other code:
    /// World Builder's version.json ({"version": "x.y.z", "removed": ["Runtime/Old.cs", ...]}) and each pack's
    /// AtomicRealmPack.json ({"name": "...", "version": "x.y.z", "worldBuilder": "x.y.z"}).
    /// </summary>
    internal static class WorldBuilderVersion
    {
        internal static Version Read(string file) => ReadField(file, "version");

        internal static Version ReadField(string file, string field)
        {
            if (!File.Exists(file)) return null;
            var m = Regex.Match(File.ReadAllText(file), "\"" + Regex.Escape(field) + "\"\\s*:\\s*\"(\\d+(\\.\\d+){1,2})\"");
            return m.Success ? Parse(m.Groups[1].Value) : null;
        }

        /// <summary>"x.y" or "x.y.z" as x.y.z (so 1.1 and 1.1.0 are equal); null when it isn't a version (four parts, or a
        /// number too big).</summary>
        internal static Version Parse(string text)
        {
            if (!Version.TryParse(text, out var v) || v.Revision >= 0) return null;
            return new Version(v.Major, v.Minor, Math.Max(0, v.Build));
        }

        internal static string ReadString(string file, string field)
        {
            if (!File.Exists(file)) return null;
            var m = Regex.Match(File.ReadAllText(file), "\"" + Regex.Escape(field) + "\"\\s*:\\s*\"([^\"]*)\"");
            return m.Success ? m.Groups[1].Value : null;
        }

        internal static IEnumerable<string> ReadRemoved(string file)
        {
            if (!File.Exists(file)) yield break;
            var list = Regex.Match(File.ReadAllText(file), "\"removed\"\\s*:\\s*\\[([^\\]]*)\\]");
            if (!list.Success) yield break;
            foreach (Match m in Regex.Matches(list.Groups[1].Value, "\"([^\"]+)\"")) yield return m.Groups[1].Value;
        }
    }
}
