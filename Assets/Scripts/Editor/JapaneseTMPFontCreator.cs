#if UNITY_EDITOR
using System.IO;
using TMPro;
using UnityEditor;
using UnityEngine;

public static class JapaneseTMPFontCreator
{
    [MenuItem("RPG/日本語TMPフォントを生成")]
    public static void CreateJapaneseFont()
    {
        string[] candidates = { "Yu Gothic UI", "Yu Gothic", "Meiryo UI", "Meiryo", "MS Gothic", "Hiragino Sans" };
        Font osFont = Font.CreateDynamicFontFromOSFont(candidates, 24);

        if (osFont == null)
        {
            EditorUtility.DisplayDialog("エラー", "日本語フォントがシステムに見つかりませんでした。", "OK");
            return;
        }

        TMP_FontAsset tmpFont = TMP_FontAsset.CreateFontAsset(osFont);
        tmpFont.name = "Japanese_Dynamic";

        const string dir  = "Assets/Fonts";
        const string path = dir + "/Japanese_Dynamic.asset";
        Directory.CreateDirectory(dir);
        AssetDatabase.CreateAsset(tmpFont, path);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        // TMP Settings の fallback に自動登録
        var fallbacks = TMP_Settings.fallbackFontAssets;
        if (fallbacks != null && !fallbacks.Contains(tmpFont))
        {
            fallbacks.Add(tmpFont);
            EditorUtility.SetDirty(AssetDatabase.LoadAssetAtPath<Object>(
                "Assets/TextMesh Pro/Resources/TMP Settings.asset"));
            AssetDatabase.SaveAssets();
        }

        Selection.activeObject = tmpFont;
        EditorUtility.DisplayDialog("完了",
            $"日本語TMP フォントを生成しました。\n{path}\n\nTMP Settings の Fallback に追加済みです。", "OK");
    }
}
#endif
