using System;
using UnityEngine;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = true)]
public class HierarchyIcon : Attribute{
    public readonly string IconPath;
    public readonly Color  IconColor;

    public HierarchyIcon(string iconPath, float r = 1f, float g = 1f, float b = 1f, float a = 1f)
    {
        IconPath = iconPath;
        IconColor = new Color(r, g, b, a);
    }

    public HierarchyIcon(string iconPath, Color color)
    {
        IconPath = iconPath;
        IconColor = color;
    }
}