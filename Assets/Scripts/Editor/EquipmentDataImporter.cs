using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEngine;

public class EquipmentDataImporter : EditorWindow
{
    private string csvText = "";
    private string outputFolder = "Assets/Data/Equipment";
    private Vector2 scrollPos;
    private string lastResult = "";
    private bool hasError = false;

    // CSVのスロット名 → EquipmentSlot enum マッピング
    private static readonly Dictionary<string, EquipmentSlot> SlotMap = new(StringComparer.OrdinalIgnoreCase)
    {
        { "Weapon",    EquipmentSlot.Weapon    },
        { "SubWeapon", EquipmentSlot.SubWeapon },
        { "Head",      EquipmentSlot.Head      },
        { "Helmet",    EquipmentSlot.Head      },
        { "Armor",     EquipmentSlot.Armor     },
        { "Chest",     EquipmentSlot.Armor     },
        { "Waist",     EquipmentSlot.Waist     },
        { "Arms",      EquipmentSlot.Arms      },
        { "Legs",      EquipmentSlot.Legs      },
    };

    [MenuItem("RPG/Equipment CSV インポーター")]
    public static void ShowWindow()
    {
        var w = GetWindow<EquipmentDataImporter>("Equipment CSV インポーター");
        w.minSize = new Vector2(500, 600);
    }

    private void OnGUI()
    {
        GUILayout.Label("Equipment CSV インポーター", EditorStyles.boldLabel);
        EditorGUILayout.Space(4);

        // 出力フォルダ
        EditorGUILayout.BeginHorizontal();
        outputFolder = EditorGUILayout.TextField("出力フォルダ", outputFolder);
        if (GUILayout.Button("選択", GUILayout.Width(50)))
        {
            string selected = EditorUtility.OpenFolderPanel("出力フォルダを選択", "Assets", "");
            if (!string.IsNullOrEmpty(selected))
            {
                int idx = selected.IndexOf("Assets", StringComparison.Ordinal);
                outputFolder = idx >= 0 ? selected.Substring(idx) : selected;
            }
        }
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.Space(4);
        GUILayout.Label("CSVを貼り付け（1行目はヘッダー）:", EditorStyles.label);

        scrollPos = EditorGUILayout.BeginScrollView(scrollPos, GUILayout.Height(300));
        csvText = EditorGUILayout.TextArea(csvText, GUILayout.ExpandHeight(true));
        EditorGUILayout.EndScrollView();

        EditorGUILayout.Space(8);

        // ヒント
        EditorGUILayout.HelpBox(
            "カラム順: itemName, itemPrice, itemDescription, equipmentSlot, ItemIcon, EquipmentMesh, Attack, Defense, MagicAttack, MagicDefense\n" +
            "equipmentSlot に使える値: Weapon / SubWeapon / Head / Helmet / Armor / Chest / Waist / Arms / Legs",
            MessageType.Info);

        EditorGUILayout.Space(4);

        GUI.enabled = !string.IsNullOrWhiteSpace(csvText);
        if (GUILayout.Button("インポート", GUILayout.Height(36)))
            Import();
        GUI.enabled = true;

        if (!string.IsNullOrEmpty(lastResult))
        {
            EditorGUILayout.Space(6);
            EditorGUILayout.HelpBox(lastResult, hasError ? MessageType.Error : MessageType.Info);
        }
    }

    private void Import()
    {
        // 出力フォルダを作成
        if (!AssetDatabase.IsValidFolder(outputFolder))
        {
            string[] parts = outputFolder.Split('/');
            string current = parts[0];
            for (int i = 1; i < parts.Length; i++)
            {
                string next = current + "/" + parts[i];
                if (!AssetDatabase.IsValidFolder(next))
                    AssetDatabase.CreateFolder(current, parts[i]);
                current = next;
            }
        }

        string[] lines = csvText.Split(new[] { "\r\n", "\n", "\r" }, StringSplitOptions.RemoveEmptyEntries);
        if (lines.Length < 2)
        {
            lastResult = "CSVにデータ行がありません。";
            hasError = true;
            return;
        }

        int created = 0, skipped = 0;
        var errors = new List<string>();

        // ヘッダー行を読んでカラムインデックスを動的に解決
        string[] headers = SplitCsvLine(lines[0]);
        var colIndex = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        for (int i = 0; i < headers.Length; i++)
            colIndex[headers[i].Trim()] = i;

        for (int row = 1; row < lines.Length; row++)
        {
            string line = lines[row].Trim();
            if (string.IsNullOrEmpty(line)) continue;

            string[] cols = SplitCsvLine(line);

            string itemName        = Get(cols, colIndex, "itemName");
            string itemDescription = Get(cols, colIndex, "itemDescription");
            string slotStr         = Get(cols, colIndex, "equipmentSlot");
            string iconFilename    = Get(cols, colIndex, "ItemIcon");
            string meshName        = Get(cols, colIndex, "EquipmentMesh");
            int price              = GetInt(cols, colIndex, "itemPrice");
            int attack             = GetInt(cols, colIndex, "Attack");
            int defense            = GetInt(cols, colIndex, "Defense");
            int magicAttack        = GetInt(cols, colIndex, "MagicAttack");
            int magicDefense       = GetInt(cols, colIndex, "MagicDefense");

            if (string.IsNullOrEmpty(itemName))
            {
                errors.Add($"行{row + 1}: itemName が空です。スキップしました。");
                skipped++;
                continue;
            }

            if (!SlotMap.TryGetValue(slotStr, out EquipmentSlot slot))
            {
                errors.Add($"行{row + 1} ({itemName}): equipmentSlot '{slotStr}' は未対応です。スキップしました。");
                skipped++;
                continue;
            }

            // アイコンスプライトを検索
            Sprite icon = FindSprite(iconFilename);
            if (icon == null && !string.IsNullOrEmpty(iconFilename))
                errors.Add($"行{row + 1} ({itemName}): アイコン '{iconFilename}' が見つかりませんでした。");

            // StatModifier 配列を構築（値が0のものは除外）
            var mods = new List<StatModifier>();
            AddMod(mods, StatType.Attack,       attack);
            AddMod(mods, StatType.Defense,       defense);
            AddMod(mods, StatType.MagicAttack,   magicAttack);
            AddMod(mods, StatType.MagicDefense,  magicDefense);

            // ScriptableObject を作成または上書き
            string assetPath = $"{outputFolder}/{itemName}.asset";
            var asset = AssetDatabase.LoadAssetAtPath<EquipmentData>(assetPath);
            bool isNew = asset == null;
            if (isNew) asset = CreateInstance<EquipmentData>();

            SetField(asset, "itemName",      itemName);
            SetField(asset, "price",         price);
            SetField(asset, "slot",          slot);
            SetField(asset, "icon",          icon);
            SetField(asset, "equipmentMesh", meshName);
            SetField(asset, "description",   itemDescription);
            SetField(asset, "statModifiers", mods.ToArray());

            if (isNew)
                AssetDatabase.CreateAsset(asset, assetPath);
            else
                EditorUtility.SetDirty(asset);

            created++;
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        string summary = $"{created} 件を作成/更新しました。{(skipped > 0 ? $" {skipped} 件スキップ。" : "")}";
        if (errors.Count > 0) summary += "\n\n警告:\n" + string.Join("\n", errors);
        lastResult = summary;
        hasError = skipped > 0 || errors.Count > 0;

        Debug.Log("[EquipmentDataImporter] " + summary);
    }

    // プロジェクト内からスプライトをファイル名で検索
    private static Sprite FindSprite(string filename)
    {
        if (string.IsNullOrEmpty(filename)) return null;
        string nameNoExt = Path.GetFileNameWithoutExtension(filename);
        foreach (string guid in AssetDatabase.FindAssets("t:Sprite " + nameNoExt))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            if (Path.GetFileNameWithoutExtension(path).Equals(nameNoExt, StringComparison.OrdinalIgnoreCase))
                return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }
        return null;
    }

    private static void AddMod(List<StatModifier> list, StatType type, int value)
    {
        if (value != 0) list.Add(new StatModifier { type = type, value = value });
    }

    // リフレクションでプライベートフィールドに値をセット
    private static void SetField(object obj, string fieldName, object value)
    {
        var field = obj.GetType().GetField(fieldName, BindingFlags.NonPublic | BindingFlags.Instance);
        field?.SetValue(obj, value);
    }

    private static string Get(string[] cols, Dictionary<string, int> index, string key)
    {
        if (!index.TryGetValue(key, out int i) || i >= cols.Length) return "";
        return cols[i].Trim();
    }

    private static int GetInt(string[] cols, Dictionary<string, int> index, string key)
    {
        string v = Get(cols, index, key);
        return int.TryParse(v, out int result) ? result : 0;
    }

    // カンマ区切りCSV（ダブルクォート対応）
    private static string[] SplitCsvLine(string line)
    {
        var fields = new List<string>();
        bool inQuotes = false;
        var current = new System.Text.StringBuilder();
        foreach (char c in line)
        {
            if (c == '"') { inQuotes = !inQuotes; continue; }
            if (c == ',' && !inQuotes) { fields.Add(current.ToString()); current.Clear(); continue; }
            current.Append(c);
        }
        fields.Add(current.ToString());
        return fields.ToArray();
    }
}
