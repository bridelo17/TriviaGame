#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

public class TriviaCSVImporter : EditorWindow
{
    private string csvPath = "";
    private string outputFolder = "Assets/TriviaQuestions";
    private bool clearExistingAssets = true;

    // Matches commas only outside double quotes
    private static readonly Regex CsvSplitter = new Regex(",(?=(?:[^\"]*\"[^\"]*\")*(?![^\"]*\"))");

    [MenuItem("Tools/Trivia/Import Syracuse CSV")]
    public static void OpenWindow()
    {
        GetWindow<TriviaCSVImporter>("Trivia CSV Importer");
    }

    private void OnGUI()
    {
        GUILayout.Label("Import Updated Trivia CSV", EditorStyles.boldLabel);
        EditorGUILayout.Space();

        EditorGUILayout.BeginHorizontal();
        csvPath = EditorGUILayout.TextField("CSV File Path", csvPath);
        if (GUILayout.Button("Browse", GUILayout.Width(70)))
        {
            string selected = EditorUtility.OpenFilePanel("Select Trivia CSV", "", "csv");
            if (!string.IsNullOrEmpty(selected))
            {
                csvPath = selected;
            }
        }
        EditorGUILayout.EndHorizontal();

        outputFolder = EditorGUILayout.TextField("Output Folder", outputFolder);
        clearExistingAssets = EditorGUILayout.Toggle("Clear Old Assets First", clearExistingAssets);

        EditorGUILayout.Space();

        GUI.enabled = !string.IsNullOrEmpty(csvPath) && File.Exists(csvPath);
        if (GUILayout.Button("Import Questions", GUILayout.Height(32)))
        {
            ImportQuestions();
        }
        GUI.enabled = true;
    }

    private void ImportQuestions()
    {
        if (!AssetDatabase.IsValidFolder(outputFolder))
        {
            string parent = Path.GetDirectoryName(outputFolder)?.Replace("\\", "/");
            string folderName = Path.GetFileName(outputFolder);
            if (!string.IsNullOrEmpty(parent) && !string.IsNullOrEmpty(folderName))
            {
                AssetDatabase.CreateFolder(parent, folderName);
            }
        }

        if (clearExistingAssets)
        {
            string[] existingGuids = AssetDatabase.FindAssets("t:TriviaQuestion", new[] { outputFolder });
            foreach (string guid in existingGuids)
            {
                AssetDatabase.DeleteAsset(AssetDatabase.GUIDToAssetPath(guid));
            }
        }

        string[] lines = File.ReadAllLines(csvPath);
        List<TriviaQuestion> importedList = new List<TriviaQuestion>();

        for (int i = 0; i < lines.Length; i++)
        {
            if (string.IsNullOrWhiteSpace(lines[i])) continue;

            string[] columns = CsvSplitter.Split(lines[i]);
            if (columns.Length < 4) continue;

            string diffRaw = Unquote(columns[0]);
            string numRaw = Unquote(columns[1]);
            string questionRaw = Unquote(columns[2]);
            string answerRaw = Unquote(columns[3]);

            // Skips the header row ("Difficulty") and any non-matching rows
            if (!Enum.TryParse(diffRaw, true, out Difficulty parsedDifficulty))
                continue;

            TriviaQuestion asset = ScriptableObject.CreateInstance<TriviaQuestion>();
            asset.difficulty = parsedDifficulty;
            asset.questionText = questionRaw;
            asset.correctAnswer = answerRaw;

            string safeNum = string.IsNullOrWhiteSpace(numRaw) ? $"Row{i + 1}" : numRaw.Trim();
            string assetPath = $"{outputFolder}/Q_{safeNum}_{parsedDifficulty}.asset";

            AssetDatabase.CreateAsset(asset, assetPath);
            importedList.Add(asset);
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        AssignToTriviaManager(importedList);
        Debug.Log($"Imported {importedList.Count} questions into '{outputFolder}'.");
    }

private void AssignToTriviaManager(List<TriviaQuestion> importedList)
{
    TriviaManager manager = FindAnyObjectByType<TriviaManager>(FindObjectsInactive.Include);
    if (manager != null)
    {
        Undo.RecordObject(manager, "Assign Imported Trivia Questions");
        manager.allQuestions = new List<TriviaQuestion>(importedList);
        EditorUtility.SetDirty(manager);
    }
}

    private static string Unquote(string value)
    {
        string trimmed = value.Trim();
        if (trimmed.StartsWith("\"") && trimmed.EndsWith("\"") && trimmed.Length >= 2)
        {
            trimmed = trimmed.Substring(1, trimmed.Length - 2);
        }
        return trimmed.Replace("\"\"", "\"");
    }
}
#endif