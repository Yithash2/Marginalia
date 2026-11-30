using UnityEngine;
using UnityEditor;

[CustomPropertyDrawer(typeof(NoNameAttribute))]
public class NoNameDrawer : PropertyDrawer {

    public override float GetPropertyHeight(SerializedProperty property, GUIContent label) {
        return EditorGUI.GetPropertyHeight(property, label, true);
    }

    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label) {
        
        label.text = "";
        EditorGUI.PropertyField(position, property, label, true);
    }
}