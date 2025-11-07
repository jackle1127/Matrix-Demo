using UnityEngine;

public class RecursiveMatrixDemo : MonoBehaviour
{
    [SerializeField] private int _numberOfChildren = 10;
    private int NumberOfChildren => transform.childCount < 2 ? 2 : _numberOfChildren;
    void Update()
    {
        if (transform.childCount != NumberOfChildren)
        {
            CreateChildren();
            return;
        }

        var child1 = transform.GetChild(0);
        var child2 = transform.GetChild(1);
        // Calculate the offset from the first child to the second child
        var offsetMatrix = child1.localToWorldMatrix.inverse * child2.localToWorldMatrix;

        for (var i = 2; i < transform.childCount; i++)
        {
            var child = transform.GetChild(i);
            var previousChild = transform.GetChild(i - 1);
            // Apply the offset to the previous child to get the current child's matrix
            var currentMatrix = previousChild.localToWorldMatrix * offsetMatrix;
            child.position = currentMatrix.GetPosition();
            child.rotation = currentMatrix.rotation;
            child.localScale = currentMatrix.lossyScale;
        }
    }

    private void CreateChildren()
    {
        // Kill all children except the first two
        for (var i = 2; i < transform.childCount; i++)
        {
            Destroy(transform.GetChild(i).gameObject);
        }

        // Create new children to match the number of children
        for (var i = 2; i < NumberOfChildren; i++)
        {
            var child = GameObject.CreatePrimitive(PrimitiveType.Cube);
            child.transform.parent = transform;
        }
    }
}
