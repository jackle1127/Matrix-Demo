using System.Collections.Generic;
using UnityEngine;

public class MatrixStackVisualizer : MonoBehaviour
{
    [SerializeField] private List<Transform> _sourceTransforms;
    [SerializeField] private List<Transform> _targetTransforms;

    void Update()
    {
        // Simulate the parent-child relationship between the different objects
        // Every Target Object in the list is a child of the previous object
        // The Source Objects provide the "local position" of each of the Target Objects
        var currentMatrix = Matrix4x4.identity;
        for (var i = 0; i < _sourceTransforms.Count; i++)
        {
            currentMatrix = currentMatrix * _sourceTransforms[i].localToWorldMatrix;
            _targetTransforms[i].position = currentMatrix.GetPosition();
            _targetTransforms[i].rotation = currentMatrix.rotation;
        }
    }
}
