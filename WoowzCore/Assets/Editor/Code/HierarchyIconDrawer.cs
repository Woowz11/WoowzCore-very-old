using UnityEditor;
using UnityEngine;
using System;
using System.Collections.Generic;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.UIElements;
using Image = UnityEngine.UI.Image;

[InitializeOnLoad]
public static class IconDrawer
{
    private const float IconSize    = 16;
    private const float IconSpacing = 2 ;
    
    private static readonly Dictionary<Type, (string Path, Color Color)> ComponentIconData = new Dictionary<Type, (string, Color)>{
        { typeof(Camera         ), ("Assets/Editor/Icons/Camera.png"     , Color.cyan  ) },
        { typeof(Light          ), ("Assets/Editor/Icons/Light.png"      , Color.yellow) },
        { typeof(Rigidbody      ), ("Assets/Editor/Icons/Physic.png"     , Color.green ) },
        { typeof(MeshRenderer   ), ("Assets/Editor/Icons/Eye.png"        , Color.gray  ) },
        { typeof(Image          ), ("Assets/Editor/Icons/Eye.png"        , Color.gray  ) },
        { typeof(RawImage       ), ("Assets/Editor/Icons/Eye.png"        , Color.gray  ) },
        { typeof(Text           ), ("Assets/Editor/Icons/T.png"          , Color.gray  ) },
        { typeof(Terrain        ), ("Assets/Editor/Icons/World.png"      , Color.white ) },
        { typeof(Animator       ), ("Assets/Editor/Icons/Animation.png"  , Color.white ) },
        { typeof(AudioSource    ), ("Assets/Editor/Icons/Audio.png"      , Color.yellow) },
        { typeof(Canvas         ), ("Assets/Editor/Icons/Canvas.png"     , Color.cyan  ) },
        { typeof(EventSystem    ), ("Assets/Editor/Icons/Speaker.png"    , Color.cyan  ) },
        { typeof(AudioListener  ), ("Assets/Editor/Icons/Headphones.png" , Color.cyan  ) },
        { typeof(SpringJoint    ), ("Assets/Editor/Icons/Spring.png"     , Color.green ) },
        { typeof(BoxCollider    ), ("Assets/Editor/Icons/Cube.png"       , Color.green ) },
        { typeof(SphereCollider ), ("Assets/Editor/Icons/Sphere.png"     , Color.green ) },
        { typeof(CapsuleCollider), ("Assets/Editor/Icons/Capsule.png"    , Color.green ) },
    };
    
    private static readonly (string Path, Color Color) EmptyIcon   = ("Assets/Editor/Icons/Folder.png" , Color.gray);
    private static readonly (string Path, Color Color) UnknownIcon = ("Assets/Editor/Icons/Unknown.png", Color.red );

    static IconDrawer(){
        EditorApplication.hierarchyWindowItemOnGUI += OnHierarchyGUI;
    }

    private static void AddIcon(List<(Texture, Color)> List, (string Path, Color Color) Data){
        Texture2D Texture = AssetDatabase.LoadAssetAtPath<Texture2D>(Data.Path);
        if(Texture != null){ AddIcon(List, (Texture, Data.Color)); }else{ AddIcon(List, UnknownIcon); }
    }
    
    private static void AddIcon(List<(Texture, Color)> List, (Texture2D Texture, Color Color) Data){
        List.Add((Data.Texture, Data.Color));
    }
    
    private static void OnHierarchyGUI(int instanceID, Rect selectionRect)
    {
        GameObject GO = EditorUtility.InstanceIDToObject(instanceID) as GameObject;
        if(GO == null){ return; }

        List<(Texture, Color)> Icons = new List<(Texture, Color)>();

        Component[] Components = GO.GetComponents<Component>();

        bool IsEmpty = true;

        foreach(Component C in Components){
            if(C == null){ continue; }
            if(C is Transform or RectTransform or CanvasRenderer){ continue; }
            IsEmpty = false; break;
        }
        
        if(IsEmpty){
            AddIcon(Icons, EmptyIcon);
        }else{
            CollectInspectorIcons (GO, Icons);
            CollectAttributeIcons (GO, Icons);
            CollectDictionaryIcons(GO, Icons);   
        }
        
        if(Icons.Count == 0){ return; }

        float Offset = 0f;

        foreach((Texture Icon, Color Color) in Icons)
        {
            if(Icon == null) continue;

            Rect IconRect = new Rect(
                selectionRect.xMax - IconSize - Offset,
                selectionRect.y + 1,
                IconSize,
                IconSize
            );

            Color __Color = GUI.color;
            GUI.color = Color;
            GUI.DrawTexture(IconRect, Icon, ScaleMode.ScaleToFit);
            GUI.color = __Color;

            Offset += IconSize + IconSpacing;
        }
    }

    private static void CollectInspectorIcons(GameObject GO, List<(Texture, Color)> Icons){
        HierarchyIcons HierarchyIcon = GO.GetComponent<HierarchyIcons>();
        if (HierarchyIcon == null || HierarchyIcon.Icons == null){ return; }

        foreach(HierarchyIcons.IconData IconData in HierarchyIcon.Icons){
            if(IconData.Icon != null){
                AddIcon(Icons, (IconData.Icon, IconData.Color));
            }
        }
    }

    private static void CollectAttributeIcons(GameObject GO, List<(Texture, Color)> Icons){
        MonoBehaviour[] Components = GO.GetComponents<MonoBehaviour>();

        foreach(MonoBehaviour Component in Components){
            if(Component == null){ continue; }

            Type Type = Component.GetType();

            object[] Attributes = Type.GetCustomAttributes(typeof(HierarchyIcon), true);
            if(Attributes == null || Attributes.Length == 0){ continue; }

            foreach(HierarchyIcon Attribute in Attributes){
                AddIcon(Icons, (Attribute.IconPath, Attribute.IconColor));
            }
        }
    }
    
    private static void CollectDictionaryIcons(GameObject GO, List<(Texture, Color)> Icons){
        Component[] Components = GO.GetComponents<Component>();

        foreach(Component Component in Components){
            if(Component == null){ continue; }

            Type Type = Component.GetType();

            if(ComponentIconData.TryGetValue(Type, out (string Path, Color Color) Data)){
                AddIcon(Icons, Data);
            }
        }
    }
}