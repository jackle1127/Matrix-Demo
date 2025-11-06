using UnityEngine;
using UnityEditor;

[CustomPropertyDrawer(typeof(Matrix4x4))]
public class MatrixCustomDrawer : PropertyDrawer
{
    private bool _useLegacyDrawer = false;

    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        EditorGUI.BeginProperty(position, label, property);

        EditorGUILayout.LabelField(label);
        _useLegacyDrawer = EditorGUILayout.Toggle("Use Legacy Drawer", _useLegacyDrawer);
        GUILayout.Space(10);
        if (_useLegacyDrawer)
        {
            EditorGUILayout.PropertyField(property);
        }
        else
        {
            var originalColor = GUI.color;
            for (var i = 0; i < 4; i++)
            {
                EditorGUILayout.BeginHorizontal();
                for (var j = 0; j < 4; j++)
                {
                    property.Next(true);
                    switch (j)
                    {
                        case 0:
                            GUI.color = new Color(1, 0.5f, .4f, 1);
                            break;
                        case 1:
                            GUI.color = new Color(0.5f, 1, 0.5f, 1);
                            break;
                        case 2:
                            GUI.color = new Color(0.5f, 0.5f, 1, 1);
                            break;
                        case 3:
                            GUI.color = new Color(1, 1, 1, 1);
                            break;
                    }
                    EditorGUILayout.TextField(property.Copy().floatValue.ToString("F3"));
                }
                EditorGUILayout.EndHorizontal();
            }
            GUI.color = originalColor;
        }

        EditorGUI.EndProperty();
    }
}
