using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

internal static class UpgradeMetaFiles
{
    const string MenuPath = "Tools/Upgrade Meta Files";
    const string Title = "升级 Meta 文件";

    [MenuItem(MenuPath, true)]
    static bool CanUpgrade() => !EditorApplication.isPlayingOrWillChangePlaymode
        && !EditorApplication.isCompiling && !EditorApplication.isUpdating;

    [MenuItem(MenuPath)]
    static void Upgrade()
    {
        var paths = AssetDatabase.GetAllAssetPaths()
            .Where(path => path.StartsWith("Assets/", StringComparison.Ordinal) && File.Exists(path))
            .ToArray();

        if (paths.Length == 0 || !EditorUtility.DisplayDialog(Title,
            $"将用当前 Unity 版本重新保存 Assets 下 {paths.Length} 个资源的 .meta 文件，并核对 GUID。\n\n" +
            "不处理文件夹、Packages 或资源本体。此操作无法通过 Undo 撤销，建议先保存 Git 进度。",
            "升级", "取消")) return;

        var before = new Dictionary<string, string>();
        bool started = false;
        try
        {
            foreach (string path in paths)
            {
                string meta = File.ReadAllText(path + ".meta");
                string guid = ReadGuid(meta);
                if (guid == null || guid != AssetDatabase.AssetPathToGUID(path))
                    throw new InvalidDataException($"GUID 缺失或与 Unity 记录不一致：{path}.meta");
                if (new FileInfo(path + ".meta").IsReadOnly)
                    throw new IOException($"文件为只读：{path}.meta");
                before.Add(path, meta);
            }

            started = true;
            AssetDatabase.ForceReserializeAssets(paths, ForceReserializeAssetsOptions.ReserializeMetadata);
        }
        catch (Exception error)
        {
            Debug.LogException(error);
            if (!started) EditorUtility.DisplayDialog(Title, $"未执行升级。\n{error.Message}", "确定");
            else Verify(before, false);
            return;
        }

        Verify(before, true);
    }

    static void Verify(Dictionary<string, string> before, bool completed)
    {
        int changed = 0;
        int errors = 0;
        foreach (var entry in before)
        {
            string file = entry.Key + ".meta";
            try
            {
                string after = File.ReadAllText(file);
                if (entry.Value == after) continue;
                changed++;
                string oldGuid = ReadGuid(entry.Value);
                string newGuid = ReadGuid(after);
                if (oldGuid == newGuid) continue;
                Debug.LogError($"{file} 的 GUID 已改变：{oldGuid} → {newGuid ?? "缺失"}");
            }
            catch (Exception error)
            {
                Debug.LogError($"无法核对 {file}：{error.Message}");
            }
            errors++;
        }

        string summary = $"共检查 {before.Count} 个 .meta 文件，内容变更 {changed} 个，GUID 核对异常 {errors} 个。";
        if (!completed || errors > 0)
            summary = "升级或核对出现异常，请查看 Console 和 Git 差异。\n" + summary;
        Debug.Log(summary);
        EditorUtility.DisplayDialog(Title, summary, "确定");
    }

    // Read the top-level GUID from disk, independent of Unity's cached asset database.
    static string ReadGuid(string meta)
    {
        using var reader = new StringReader(meta);
        while (reader.ReadLine() is string line)
            if (line.StartsWith("guid:", StringComparison.Ordinal))
                return line.Substring(5).Trim();
        return null;
    }
}
