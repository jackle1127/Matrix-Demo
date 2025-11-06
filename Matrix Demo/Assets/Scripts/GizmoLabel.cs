using UnityEngine;

public class GizmoLabel : MonoBehaviour
{
    public string Label = "";
    [SerializeField] Vector3 _labelOffset = Vector3.up * 0.5f;
    [SerializeField] Color _labelColor = Color.cyan;
    [SerializeField] int _fontSize = 32;

#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        if (!string.IsNullOrEmpty(Label))
        {
            UnityEditor.Handles.Label(transform.position + _labelOffset, Label, new GUIStyle() { fontSize = _fontSize, normal = { textColor = _labelColor } });
        }
    }
#endif

}
