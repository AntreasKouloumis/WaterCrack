using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace LudoGrade.WaterCrack.Editor
{
    /// <summary>A ScriptableObject type found in the project, with how many assets of it live under Assets/.</summary>
    public sealed class TuningType
    {
        public Type Type;
        public int AssetCount;
        public string FullName => Type.FullName;
        public string ShortName => Type.Name;
    }

    /// <summary>Exports every ScriptableObject asset of chosen types to JSON, one file per type, for the WaterCrack skill.</summary>
    public static class TuningExporter
    {
        private const string LogPrefix = "[WaterCrack]";

        /// <summary>The ScriptableObject types that have at least one asset under Assets/, most assets first.</summary>
        public static List<TuningType> FindTypes()
        {
            Dictionary<Type, TuningType> byType = new();

            foreach (string guid in AssetDatabase.FindAssets("t:ScriptableObject", new[] { "Assets" }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                Type type = AssetDatabase.GetMainAssetTypeAtPath(path);
                if (type == null || !typeof(ScriptableObject).IsAssignableFrom(type))
                    continue;

                if (!byType.TryGetValue(type, out TuningType entry))
                {
                    entry = new TuningType { Type = type };
                    byType.Add(type, entry);
                }

                entry.AssetCount++;
            }

            List<TuningType> types = new(byType.Values);
            types.Sort((a, b) => a.AssetCount != b.AssetCount
                ? b.AssetCount.CompareTo(a.AssetCount)
                : string.CompareOrdinal(a.FullName, b.FullName));
            return types;
        }

        /// <summary>Collects every main asset of exactly this type under Assets/, sorted by path.</summary>
        public static List<ExportedAsset> CollectAssets(Type type)
        {
            List<ExportedAsset> assets = new();

            foreach (string guid in AssetDatabase.FindAssets("t:" + type.Name, new[] { "Assets" }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (AssetDatabase.GetMainAssetTypeAtPath(path) != type)
                    continue;

                ScriptableObject asset = AssetDatabase.LoadAssetAtPath<ScriptableObject>(path);
                if (asset == null)
                    continue;

                assets.Add(new ExportedAsset
                {
                    Name = asset.name,
                    Path = path,
                    Guid = guid,
                    Json = EditorJsonUtility.ToJson(asset, true),
                });
            }

            assets.Sort((a, b) => string.CompareOrdinal(a.Path, b.Path));
            return assets;
        }

        /// <summary>Writes one type's export and returns the file path.</summary>
        public static string ExportType(Type type, string outputFolder = WaterCrackInfo.DefaultOutputFolder)
        {
            List<ExportedAsset> assets = CollectAssets(type);
            string document = TuningExport.BuildDocument(type.FullName, assets, Application.unityVersion);

            Directory.CreateDirectory(outputFolder);
            string path = Path.Combine(outputFolder, TuningExport.FileNameFor(type.FullName));
            File.WriteAllText(path, document);
            return path;
        }

        /// <summary>Finds project types by full or short name. Unknown names are returned in missing.</summary>
        public static List<Type> ResolveTypes(IEnumerable<string> requested, List<string> missing)
        {
            List<TuningType> available = FindTypes();
            List<Type> resolved = new();

            foreach (string name in requested)
            {
                Type match = null;
                foreach (TuningType candidate in available)
                {
                    if (!TuningExport.MatchesTypeName(candidate.FullName, candidate.ShortName, name))
                        continue;

                    match = candidate.Type;
                    break;
                }

                if (match == null)
                    missing?.Add(name);
                else if (!resolved.Contains(match))
                    resolved.Add(match);
            }

            return resolved;
        }

        /// <summary>
        /// Batch mode entry point. Arguments: -watercrackTypes "EnemyData,WeaponData" or -watercrackAll, and optionally
        /// -watercrackOut folder. Exits with 0 on success, 1 on failure.
        /// </summary>
        public static void RunFromCommandLine()
        {
            int exitCode = 0;

            try
            {
                string[] args = Environment.GetCommandLineArgs();
                string outputFolder = GetArgument(args, "-watercrackOut");
                if (string.IsNullOrEmpty(outputFolder))
                    outputFolder = WaterCrackInfo.DefaultOutputFolder;

                List<Type> types = new();
                if (HasFlag(args, "-watercrackAll"))
                {
                    foreach (TuningType type in FindTypes())
                        types.Add(type.Type);
                }
                else
                {
                    List<string> missing = new();
                    types = ResolveTypes(TuningExport.ParseTypeList(GetArgument(args, "-watercrackTypes")), missing);
                    foreach (string name in missing)
                        Debug.LogWarning($"{LogPrefix} No ScriptableObject assets of type {name} under Assets/.");
                }

                if (types.Count == 0)
                    throw new ArgumentException("No types to export. Pass -watercrackTypes \"TypeA,TypeB\" or -watercrackAll.");

                foreach (Type type in types)
                    Debug.Log($"{LogPrefix} Exported {type.FullName} to {Path.GetFullPath(ExportType(type, outputFolder))}");
            }
            catch (Exception exception)
            {
                Debug.LogError($"{LogPrefix} {exception.Message}");
                exitCode = 1;
            }

            EditorApplication.Exit(exitCode);
        }

        public static string GetArgument(string[] args, string name)
        {
            for (int i = 0; i < args.Length - 1; i++)
                if (string.Equals(args[i], name, StringComparison.OrdinalIgnoreCase))
                    return args[i + 1];

            return string.Empty;
        }

        public static bool HasFlag(string[] args, string name)
        {
            foreach (string arg in args)
                if (string.Equals(arg, name, StringComparison.OrdinalIgnoreCase))
                    return true;

            return false;
        }
    }
}
