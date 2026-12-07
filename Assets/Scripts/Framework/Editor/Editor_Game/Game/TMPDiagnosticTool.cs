using System.Text;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

// TMP 空引用诊断工具
// 用途：定位 MaterialReferenceManager.cs:525 的 NullReferenceException
//   该崩溃在 Canvas rebuild 阶段发生，堆栈里没有对象名，且崩溃点访问的是
//   运行时派生的 fontAsset.material，静态 grep 序列化字段查不出来。
// 用法：菜单 Tools/诊断/TMP——提供"扫描当前场景"和"扫描所有Prefab"两个入口。
// 判定：font == null / font.material == null / fontSharedMaterial == null 任一成立即报错节点。
public static class TMPDiagnosticTool
{
    [MenuItem("Tools/诊断/TMP/扫描当前场景")]
    public static void scanActiveScene()
    {
        int problemCount = 0;
        int totalCount = 0;
        Scene scene = SceneManager.GetActiveScene();
        GameObject[] roots = scene.GetRootGameObjects();
        foreach (GameObject root in roots)
        {
            TMP_Text[] texts = root.GetComponentsInChildren<TMP_Text>(true);
            foreach (TMP_Text text in texts)
            {
                ++totalCount;
                if (checkOne(text))
                {
                    ++problemCount;
                }
            }
        }
        Debug.Log("[TMP诊断] 场景:" + scene.name + ", 扫描TMP组件:" + totalCount + ", 空引用:" + problemCount);
    }

    [MenuItem("Tools/诊断/TMP/扫描所有Prefab")]
    public static void scanAllPrefabs()
    {
        int problemCount = 0;
        int totalCount = 0;
        string[] guids = AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/GameResources" });
        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab == null)
            {
                continue;
            }
            TMP_Text[] texts = prefab.GetComponentsInChildren<TMP_Text>(true);
            foreach (TMP_Text text in texts)
            {
                ++totalCount;
                if (checkOne(text))
                {
                    Debug.LogError("[TMP诊断] 所属Prefab:" + path);
                }
            }
        }
        Debug.Log("[TMP诊断] 扫描Prefab的TMP组件:" + totalCount + ", 空引用:" + problemCount);
    }

    // 检查单个 TMP_Text 的字体/材质引用，返回是否有问题
    private static bool checkOne(TMP_Text text)
    {
        TMP_FontAsset font = text.font;
        bool fontNull = font == null;
        bool fontMatNull = !fontNull && font.material == null;
        Material sharedMat = fontNull ? null : text.fontSharedMaterial;
        bool sharedMatNull = !fontNull && sharedMat == null;

        if (!fontNull && !fontMatNull && !sharedMatNull)
        {
            return false;
        }

        StringBuilder sb = new StringBuilder();
        sb.Append("[TMP诊断] 问题节点:" + getFullPath(text.transform));
        sb.Append(", text:").Append(text.text == null ? "null" : ("\"" + text.text + "\""));
        sb.Append(", font:").Append(fontNull ? "NULL" : font.name);
        sb.Append(", font.material:").Append(fontNull ? "N/A" : (fontMatNull ? "NULL" : font.material.name));
        sb.Append(", fontSharedMaterial:").Append(sharedMatNull ? "NULL" : (sharedMat == null ? "N/A" : sharedMat.name));
        Debug.LogError(sb.ToString());
        return true;
    }

    // 获取节点从根到当前的完整路径
    private static string getFullPath(Transform t)
    {
        StringBuilder sb = new StringBuilder();
        while (t != null)
        {
            if (sb.Length > 0)
            {
                sb.Insert(0, "/");
            }
            sb.Insert(0, t.name);
            t = t.parent;
        }
        return sb.ToString();
    }
}
