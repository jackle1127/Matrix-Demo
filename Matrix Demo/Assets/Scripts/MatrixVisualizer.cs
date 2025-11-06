using UnityEngine;

public class MatrixVisualizer : MonoBehaviour
{
    public Matrix4x4 _currentMatrix;
    
    void Update()
    {
        UpdateMatrix();
    }

    private void UpdateMatrix()
    {
        _currentMatrix = transform.localToWorldMatrix;
    }

    void OnDrawGizmos()
    {
        UpdateMatrix();

        MatrixUtilities.DrawMatrix(_currentMatrix);
    }
}
