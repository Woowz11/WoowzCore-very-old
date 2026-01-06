using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public class HierarchyIcons : MonoBehaviour{
	[System.Serializable]
	public struct IconData{
		public Texture2D Icon;
		public Color     Color;

		public IconData(Texture2D Icon){
			this.Icon = Icon;
			Color = Color.white;
		}
	}

	[Tooltip("Иконки для отображения в Hierarchy")]
	public List<IconData> Icons = new List<IconData>();
}
