using UnityEngine;
using System.Collections;

#if UNITY_EDITOR
using UnityEditor;
#endif

/// <summary>
/// Visualizes the matrix operations for inverse matrix and moving to a new matrix
/// </summary>
public class InverseMatrixVisualizer : MonoBehaviour
{
    [SerializeField] private float _duration = 1f;
    [SerializeField] private GizmoLabel _parentLabel;
    [SerializeField] private GizmoLabel _childLabel;
    [SerializeField] private Transform _transformToMoveTo;
    public Transform TransformToMoveTo => _transformToMoveTo;

    public void VisualizeMoveToMatrix(Matrix4x4 endMatrix, string parentLabel, string childLabel)
    {
        StartCoroutine(VisualizeInverseMatrixCoroutine(transform.localToWorldMatrix, endMatrix, parentLabel, childLabel));
    }

    private IEnumerator VisualizeInverseMatrixCoroutine(Matrix4x4 startMatrix, Matrix4x4 endMatrix, string parentLabel, string childLabel)
    {
        void LerpMatrix(Matrix4x4 startMatrix, Matrix4x4 endMatrix, float alpha)
        {
            var newMatrix = Matrix4x4.identity;
            for (var i = 0; i < 4; i++)
            {
                for (var j = 0; j < 4; j++)
                {
                    newMatrix[i, j] = Mathf.Lerp(startMatrix[i, j], endMatrix[i, j], alpha);
                }
            }
            transform.position = newMatrix.GetPosition();
            transform.rotation = newMatrix.rotation;
            transform.localScale = newMatrix.lossyScale;
        }

        var time = 0f;
        
        while (time < _duration)
        {
            time += Time.deltaTime;
            LerpMatrix(startMatrix, endMatrix, time / _duration);

            yield return null;
        }

        LerpMatrix(startMatrix, endMatrix, 1f);
        _parentLabel.Label = parentLabel;
        _childLabel.Label = childLabel;
    }

#if UNITY_EDITOR
    [CustomEditor(typeof(InverseMatrixVisualizer))]
    public class InverseMatrixVisualizerEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();

            var inverseMatrixVisualizer = (InverseMatrixVisualizer) target;
            if (GUILayout.Button("Inverse Matrix"))
            {
                inverseMatrixVisualizer.VisualizeMoveToMatrix(Matrix4x4.identity, "A⁻¹A", "A⁻¹B");
            }

            if (GUILayout.Button("Move to New Matrix"))
            {
                inverseMatrixVisualizer.VisualizeMoveToMatrix(inverseMatrixVisualizer.TransformToMoveTo.localToWorldMatrix, "CA⁻¹A", "CA⁻¹B");
            }
        }
    }
#endif

}
