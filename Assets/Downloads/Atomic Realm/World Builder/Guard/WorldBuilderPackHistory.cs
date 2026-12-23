using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace AtomicRealm.WorldBuilder.Guard
{
    /// <summary>
    /// Remembers each installed pack's version (from Assets/Atomic Realm/&lt;Pack&gt;/AtomicRealmPack.json) in
    /// ProjectSettings/Packages/AtomicRealm/packs.json, so an older pack imported over a newer copy (e.g. a single pack
    /// over the one inside Industrial World) is noticed: a pack whose version went down is reported once, then the lower
    /// version is remembered. Nothing is undone: a pack's files may hold the user's own edits. The record lives in
    /// ProjectSettings so it survives a deleted Library and goes with the project's version control (a branch with an
    /// older pack has its own record, so switching branches reports nothing). It only knows a version once a check has
    /// seen it: a newer and an older package imported in one queue aren't compared.
    /// </summary>
    internal static class WorldBuilderPackHistory
    {
        internal const string RecordFile = "ProjectSettings/Packages/AtomicRealm/packs.json";

        /// <summary>
        /// The World Builder version of this code; kept equal to version.json (a test checks). The history runs only when
        /// the World Builder on disk is this one: otherwise an import has just put another version there, and that
        /// version's code is about to load (the newest, once the guard has put it back), so only the newest code ever
        /// reads and writes the record.
        /// </summary>
        internal const string CodeVersion = "0.11.0";

        const string PackFile = "AtomicRealmPack.json";

        // Self-contained on purpose: an older pack's import overwrites the other Guard files with their older copies but
        // leaves this one (an import never deletes), and it must still compile next to them. So it uses nothing of theirs.

        /// <summary>
        /// Compares every pack folder under <paramref name="packsRoot"/> with the record at <paramref name="record"/>,
        /// updates the record, and returns the packs whose version went down, as "name: from x to y". A record written by
        /// a newer World Builder than <paramref name="codeVersion"/> is left alone (its code knows better).
        /// <paramref name="error"/>: why the record couldn't be read or written (e.g. a locked file), or null; the
        /// downgrades found are returned all the same.
        /// </summary>
        internal static List<string> Update(string packsRoot, string record, out string error, string codeVersion = CodeVersion)
        {
            var downgrades = new List<string>();
            error = null;
            if (!Directory.Exists(packsRoot)) return downgrades;
            var code = ParseVersion(codeVersion);
            Version writer;
            Dictionary<string, Version> known;
            // an unreadable record (locked): nothing to compare with, and not overwritten
            try { (writer, known) = Read(record); }
            catch (Exception e) { error = e.Message; return downgrades; }
            if (writer != null && code != null && writer > code) return downgrades;
            var now = new SortedDictionary<string, Version>(known, StringComparer.Ordinal);
            foreach (var dir in Directory.GetDirectories(packsRoot))
            {
                var file = Path.Combine(dir, PackFile);
                string text;
                try { text = File.Exists(file) ? File.ReadAllText(file) : null; }
                catch (Exception) { continue; }                                    // a pack file that can't be read: skipped
                var version = ParseVersion(Field(text, "version"));
                if (version == null) continue;
                var folder = Path.GetFileName(dir);
                if (known.TryGetValue(folder, out var was) && version < was)
                    downgrades.Add($"{Field(text, "name") ?? folder}: from {was} to {version}");
                now[folder] = version;
            }
            // written only when something changed, so the file (in version control) changes only with a pack's version;
            // a record that can't be written (locked, read-only folder): the downgrades are still reported
            if (writer != code || !now.SequenceEqual(known.OrderBy(p => p.Key, StringComparer.Ordinal)))
                try { Write(record, code, now); }
                catch (Exception e) { error = e.Message; }
            return downgrades;
        }

        /// <summary>"x.y" or "x.y.z" as x.y.z (so 1.1 and 1.1.0 are equal); null when it isn't a version (four parts, a
        /// number too big, text).</summary>
        internal static Version ParseVersion(string text)
        {
            if (text == null || !Version.TryParse(text, out var v) || v.Revision >= 0) return null;
            return new Version(v.Major, v.Minor, Math.Max(0, v.Build));
        }

        // a string field of a small JSON file, or null
        static string Field(string json, string field)
        {
            if (json == null) return null;
            var m = Regex.Match(json, "\"" + Regex.Escape(field) + "\"\\s*:\\s*\"([^\"]*)\"");
            return m.Success ? m.Groups[1].Value : null;
        }

        // the writer's World Builder version and the packs' versions; a missing record is empty
        static (Version writer, Dictionary<string, Version> packs) Read(string record)
        {
            var known = new Dictionary<string, Version>(StringComparer.Ordinal);
            if (!File.Exists(record)) return (null, known);
            var text = File.ReadAllText(record);
            var writer = ParseVersion(Field(text, "worldBuilder"));
            var packs = Regex.Match(text, "\"packs\"\\s*:\\s*\\{([^}]*)\\}");
            if (packs.Success)
                foreach (Match m in Regex.Matches(packs.Groups[1].Value, "\"([^\"]+)\"\\s*:\\s*\"([^\"]*)\""))
                    if (ParseVersion(m.Groups[2].Value) is Version v) known[m.Groups[1].Value] = v;
            return (writer, known);
        }

        static void Write(string record, Version writer, SortedDictionary<string, Version> packs)
        {
            var text = new StringBuilder("{\n");
            if (writer != null) text.Append($"  \"worldBuilder\": \"{writer}\",\n");
            text.Append("  \"packs\": {\n");
            text.Append(string.Join(",\n", packs.Select(p => $"    \"{p.Key}\": \"{p.Value}\"")));
            text.Append("\n  }\n}\n");
            Directory.CreateDirectory(Path.GetDirectoryName(record));
            if (File.Exists(record)) File.SetAttributes(record, FileAttributes.Normal);    // read-only under version control
            File.WriteAllText(record, text.ToString());
        }
    }
}
