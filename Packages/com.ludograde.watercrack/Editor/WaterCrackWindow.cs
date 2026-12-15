using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace LudoGrade.WaterCrack.Editor
{
    /// <summary>Window > Analysis > WaterCrack: pick the ScriptableObject types that hold tuning data and export them to JSON.</summary>
    public sealed class WaterCrackWindow : EditorWindow
    {
        private readonly List<TuningType> _types = new();
        private readonly HashSet<Type> _selected = new();
        private readonly List<string> _lastExports = new();
        private string _outputFolder = WaterCrackInfo.DefaultOutputFolder;
        private Vector2 _scroll;
        private bool _scanned;

        [MenuItem("Window/Analysis/WaterCrack")]
        public static void Open() => GetWindow<WaterCrackWindow>("WaterCrack");

        private void OnEnable()
        {
            if (!_scanned)
                Scan();
        }

        private void OnGUI()
        {
            EditorGUILayout.LabelField("Tuning data export", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox("Tick the ScriptableObject types that hold your game's numbers (rewards, costs, cooldowns, drop rates), then export. The WaterCrack skill reads the files to build its incentive table.", MessageType.None);

            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Rescan project"))
                    Scan();

                GUILayout.FlexibleSpace();
                if (GUILayout.Button("Select all", GUILayout.Width(80)))
                {
                    foreach (TuningType type in _types)
                        _selected.Add(type.Type);
                }

                if (GUILayout.Button("Select none", GUILayout.Width(90)))
                    _selected.Clear();
            }

            if (_types.Count == 0)
                EditorGUILayout.HelpBox("No ScriptableObject assets found under Assets/.", MessageType.Info);

            _scroll = EditorGUILayout.BeginScrollView(_scroll);
            foreach (TuningType type in _types)
                DrawType(type);
            EditorGUILayout.EndScrollView();

            _outputFolder = EditorGUILayout.TextField("Output folder", _outputFolder);

            using (new EditorGUI.DisabledScope(_selected.Count == 0))
            {
                if (GUILayout.Button($"Export {_selected.Count} type(s)", GUILayout.Height(28)))
                    Export();
            }

            if (_lastExports.Count == 0)
                return;

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Last export", EditorStyles.boldLabel);
            foreach (string path in _lastExports)
                EditorGUILayout.SelectableLabel(path, GUILayout.Height(EditorGUIUtility.singleLineHeight));
        }

        private void DrawType(TuningType type)
        {
            bool selected = _selected.Contains(type.Type);
            bool toggled = EditorGUILayout.ToggleLeft($"{type.FullName}  ({type.AssetCount})", selected);
            if (toggled == selected)
                return;

            if (toggled)
                _selected.Add(type.Type);
            else
                _selected.Remove(type.Type);
        }

        private void Scan()
        {
            _types.Clear();
            _types.AddRange(TuningExporter.FindTypes());
            _selected.RemoveWhere(selected => !_types.Exists(type => type.Type == selected));
            _scanned = true;
        }

        private void Export()
        {
            _lastExports.Clear();

            foreach (TuningType type in _types)
            {
                if (!_selected.Contains(type.Type))
                    continue;

                string path = TuningExporter.ExportType(type.Type, _outputFolder);
                _lastExports.Add(Path.GetFullPath(path));
            }

            Debug.Log($"[WaterCrack] Exported {_lastExports.Count} type(s) to {Path.GetFullPath(_outputFolder)}");
        }
    }
}
