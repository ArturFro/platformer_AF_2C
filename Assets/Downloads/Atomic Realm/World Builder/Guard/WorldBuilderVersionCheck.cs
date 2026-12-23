using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;

namespace AtomicRealm.WorldBuilder.Guard
{
    /// <summary>
    /// Tells the user when the installed World Builder is older than an installed pack needs. Every pack folder
    /// (Assets/Atomic Realm/&lt;Pack&gt;/) has an AtomicRealmPack.json with the World Builder version it needs.
    /// Checked when the editor starts or reloads and after every package import; a given shortfall is reported
    /// once per editor session. This catches what the import guard can't put right, e.g. several packs imported
    /// at once into a new project. It also reports a pack whose version went down (an older package imported over a
    /// newer copy; <see cref="WorldBuilderPackHistory"/>). Both run in the newest World Builder's code: after an older
    /// pack's import the guard puts the newer World Builder back, and its code loads.
    /// </summary>
    [InitializeOnLoad]
    internal static class WorldBuilderVersionCheck
    {
        const string PackFile = "AtomicRealmPack.json";
        const string ReportedKey = "AtomicRealm.WorldBuilder.VersionCheck.Reported";
        const string RecordWarnedKey = "AtomicRealm.WorldBuilder.VersionCheck.RecordWarned";
        const string DowngradesKey = "AtomicRealm.WorldBuilder.VersionCheck.Downgrades";

        static WorldBuilderVersionCheck()
        {
            EditorApplication.delayCall += Check;
            AssetDatabase.importPackageCompleted += package => EditorApplication.delayCall += Check;
        }

        internal static void Check()
        {
            // mid-import the older copy is on disk only until the guard puts the newer one back
            if (WorldBuilderImportGuard.Restoring) return;
            var installed = WorldBuilderVersion.Read(WorldBuilderImportGuard.VersionFile);
            var root = Path.GetDirectoryName(WorldBuilderImportGuard.Root);
            if (!Directory.Exists(root)) return;
            ReportDowngrades(root, installed);

            var missing = new List<string>();
            foreach (var dir in Directory.GetDirectories(root))
            {
                var file = Path.Combine(dir, PackFile);
                var needs = WorldBuilderVersion.ReadField(file, "worldBuilder");
                if (needs == null || (installed != null && installed >= needs)) continue;
                var name = WorldBuilderVersion.ReadString(file, "name") ?? Path.GetFileName(dir);
                missing.Add($"{name} needs World Builder {needs}");
            }
            if (missing.Count == 0) return;

            string have = installed == null ? "No World Builder is installed" : $"World Builder {installed} is installed";
            string advice = "Update or re-import the pack (it includes World Builder).";
            string message = string.Join("\n", missing) + $"\n\n{have}. {advice}";
            if (SessionState.GetString(ReportedKey, "") == message) return;
            SessionState.SetString(ReportedKey, message);
            UnityEngine.Debug.LogWarning($"Atomic Realm: {string.Join("; ", missing)}. {have}. {advice}");
            if (!UnityEngine.Application.isBatchMode) EditorUtility.DisplayDialog("Atomic Realm World Builder", message, "OK");
        }

        // a pack whose version went down since it was last seen: reported once (the record then holds the lower version).
        // Only in the code of the World Builder on disk (another version on disk: its code is about to load), and never
        // at the cost of the editor or of the check below: a problem (a locked file) is one warning
        static void ReportDowngrades(string root, System.Version installed)
        {
            if (installed == null || installed != WorldBuilderPackHistory.ParseVersion(WorldBuilderPackHistory.CodeVersion)) return;
            List<string> downgrades;
            string error;
            try { downgrades = WorldBuilderPackHistory.Update(root, WorldBuilderPackHistory.RecordFile, out error); }
            catch (System.Exception e) { downgrades = new List<string>(); error = e.Message; }
            // the record unreadable or unwritable (locked): said once per session (a downgrade found is still reported)
            if (error != null && !SessionState.GetBool(RecordWarnedKey, false))
            {
                SessionState.SetBool(RecordWarnedKey, true);
                UnityEngine.Debug.LogWarning($"Atomic Realm: the pack history ({WorldBuilderPackHistory.RecordFile}) couldn't be read or saved: {error}. Make the file writable.");
            }
            if (downgrades.Count == 0) return;
            // not written down (the record unwritable), it would come back at every load: once per session then
            string said = string.Join("; ", downgrades);
            if (error != null && SessionState.GetString(DowngradesKey, "") == said) return;
            SessionState.SetString(DowngradesKey, said);
            string advice = "An older package was imported over a newer copy. To get the newer version back, import the "
                + "newest package that contains it again (the pack itself, or a bundle such as Industrial World).";
            UnityEngine.Debug.LogWarning($"Atomic Realm: older pack versions installed: {string.Join("; ", downgrades)}. {advice}");
            if (!UnityEngine.Application.isBatchMode) EditorUtility.DisplayDialog("Atomic Realm", "Older pack versions installed:\n" + string.Join("\n", downgrades) + "\n\n" + advice, "OK");
        }
    }
}
