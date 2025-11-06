using UnityEngine;

public class MatrixOffsetVisualizer : MonoBehaviour
{
    [SerializeField] private Transform _fromMatrixTransform;
    [SerializeField] private Transform _toMatrixTransform;
    [SerializeField] private Transform _anchorTransform;
    [SerializeField] private Transform _targetTransform;

    void Update()
    {
        // Calculate the delta matrix from the FROM matrix to the TO matrix
        var deltaMatrix = _fromMatrixTransform.localToWorldMatrix.inverse * _toMatrixTransform.localToWorldMatrix;
        // Apply the delta matrix to the anchor transform to get the target matrix
        var targetMatrix = _anchorTransform.localToWorldMatrix * deltaMatrix;

        // Unity doesn't support setting the matrix directly, so we need to set the position, rotation, and scale separately
        // This is just a workaround to visualize the matrix on the transform
        _targetTransform.position = targetMatrix.GetPosition();
        _targetTransform.rotation = targetMatrix.rotation;
        _targetTransform.localScale = targetMatrix.lossyScale;
    }
}
