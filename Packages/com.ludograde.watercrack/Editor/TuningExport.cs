using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace LudoGrade.WaterCrack.Editor
{
    public static class WaterCrackInfo
    {
        public const string Tool = "WaterCrack";
        public const string Version = "0.1.0";
        public const string DefaultOutputFolder = "WaterCrackExports";
    }

    /// <summary>One asset to export: where it lives and Unity's own JSON of it.</summary>
    public sealed class ExportedAsset
    {
        public string Name = string.Empty;
        public string Path = string.Empty;
        public string Guid = string.Empty;

        /// <summary>The asset serialized by Unity, as valid JSON. Embedded as is.</summary>
        public string Json = "{}";
    }

    /// <summary>
    /// Builds the export document for one ScriptableObject type. Pure logic with no Unity calls, so it can be tested.
    /// Object references inside an asset's data appear as Unity writes them, with the guid of the asset they point to;
    /// every exported asset lists its own guid so the agent can resolve them.
    /// </summary>
    public static class TuningExport
    {
        public static string BuildDocument(string typeName, IReadOnlyList<ExportedAsset> assets, string unityVersion = "")
        {
            if (typeName == null) throw new ArgumentNullException(nameof(typeName));
            if (assets == null) throw new ArgumentNullException(nameof(assets));

            StringBuilder json = new();
            json.Append("{\n");
            AppendField(json, "tool", WaterCrackInfo.Tool);
            AppendField(json, "version", WaterCrackInfo.Version);
            AppendField(json, "type", typeName);
            AppendField(json, "unityVersion", unityVersion ?? string.Empty);
            json.Append("  \"count\": ").Append(assets.Count.ToString(CultureInfo.InvariantCulture)).Append(",\n");
            json.Append("  \"assets\": [");

            for (int i = 0; i < assets.Count; i++)
            {
                ExportedAsset asset = assets[i];
                json.Append(i == 0 ? "\n" : ",\n");
                json.Append("    {\n");
                json.Append("      \"name\": ").Append(Quote(asset.Name)).Append(",\n");
                json.Append("      \"path\": ").Append(Quote(asset.Path)).Append(",\n");
                json.Append("      \"guid\": ").Append(Quote(asset.Guid)).Append(",\n");
                json.Append("      \"data\": ").Append(Indent(string.IsNullOrWhiteSpace(asset.Json) ? "{}" : asset.Json.Trim(), "      ")).Append('\n');
                json.Append("    }");
            }

            json.Append(assets.Count > 0 ? "\n  ]\n" : "]\n");
            json.Append('}');
            return json.ToString();
        }

        /// <summary>A file name for a type's export: the type name with anything unsafe replaced, plus ".json".</summary>
        public static string FileNameFor(string typeName)
        {
            StringBuilder name = new();
            foreach (char c in typeName ?? string.Empty)
                name.Append(char.IsLetterOrDigit(c) || c == '.' || c == '_' || c == '-' ? c : '_');

            if (name.Length == 0)
                name.Append("Unnamed");

            return name.Append(".json").ToString();
        }

        /// <summary>Splits a comma or semicolon separated list of type names, trimmed, without empty entries or duplicates.</summary>
        public static List<string> ParseTypeList(string value)
        {
            List<string> names = new();
            if (string.IsNullOrWhiteSpace(value))
                return names;

            foreach (string part in value.Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries))
            {
                string name = part.Trim();
                if (name.Length > 0 && !names.Contains(name))
                    names.Add(name);
            }

            return names;
        }

        /// <summary>True when a type matches a requested name, by full name or by short name.</summary>
        public static bool MatchesTypeName(string fullName, string shortName, string requested) =>
            string.Equals(requested, fullName, StringComparison.Ordinal) || string.Equals(requested, shortName, StringComparison.Ordinal);

        public static string Quote(string value)
        {
            StringBuilder quoted = new();
            quoted.Append('"');

            foreach (char c in value ?? string.Empty)
            {
                switch (c)
                {
                    case '"': quoted.Append("\\\""); break;
                    case '\\': quoted.Append("\\\\"); break;
                    case '\n': quoted.Append("\\n"); break;
                    case '\r': quoted.Append("\\r"); break;
                    case '\t': quoted.Append("\\t"); break;
                    default:
                        if (c < ' ')
                            quoted.Append("\\u").Append(((int)c).ToString("x4", CultureInfo.InvariantCulture));
                        else
                            quoted.Append(c);
                        break;
                }
            }

            return quoted.Append('"').ToString();
        }

        private static void AppendField(StringBuilder json, string name, string value) =>
            json.Append("  ").Append(Quote(name)).Append(": ").Append(Quote(value)).Append(",\n");

        /// <summary>Indents every line after the first, so embedded JSON lines up with the document.</summary>
        private static string Indent(string text, string indent) =>
            text.Replace("\r\n", "\n").Replace("\n", "\n" + indent);
    }
}
