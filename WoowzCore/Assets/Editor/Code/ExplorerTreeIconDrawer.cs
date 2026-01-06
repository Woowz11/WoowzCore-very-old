using System.IO;
using UnityEditor;
using UnityEngine;

[InitializeOnLoad]
public static class ExplorerTreeIconDrawer {
    private static readonly Color TreeBackgroundColor     = new Color32(0x38, 0x38, 0x38, 0xFF);
    private static readonly Color ExplorerBackgroundColor = new Color32(0x33, 0x33, 0x33, 0xFF);

    static ExplorerTreeIconDrawer(){
        EditorApplication.projectWindowItemOnGUI += OnProjectGUI;
    }

    private static void OnProjectGUI(string guid, Rect rect){
        string path = AssetDatabase.GUIDToAssetPath(guid);

        if(string.IsNullOrEmpty(path) || Event.current.type != EventType.Repaint || !File.GetAttributes(path).HasFlag(FileAttributes.Directory)){
            return;
        }

        // формируем имя иконки по пути: Assets/Code/ -> Assets_Code.png
        string iconName = path.Replace('/', '_') + ".png";
        string iconPath = Path.Combine("Assets/Editor/Icons/Folder", iconName);
        Texture2D icon = AssetDatabase.LoadAssetAtPath<Texture2D>(iconPath);

        if(icon == null){ return; }

        Rect iconRect;
        if(rect.height > 20){
            iconRect = new Rect(rect.x - 1, rect.y - 1, rect.width + 2, rect.width + 2);
        }
        else if(rect.x > 20){
            iconRect = new Rect(rect.x - 1, rect.y - 1, rect.height + 2, rect.height + 2);
        }
        else{
            iconRect = new Rect(rect.x + 2, rect.y - 1, rect.height + 2, rect.height + 2);
        }

        Color prevColor = GUI.color;
        GUI.color = rect.height > 20 ? ExplorerBackgroundColor : TreeBackgroundColor;
        GUI.DrawTexture(iconRect, Texture2D.whiteTexture);
        GUI.color = prevColor;

        GUI.DrawTexture(iconRect, icon);
    }
}