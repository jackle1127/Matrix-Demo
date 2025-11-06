using UnityEngine;

public static class MatrixUtilities
{
    /// <summary>
    /// Draws an arrow from the start point to the end point
    /// </summary>
    /// <param name="start">The start point of the arrow</param>
    /// <param name="end">The end point of the arrow</param>
    /// <param name="arrowHeadSize">The size of the arrow head</param>
    public static void DrawArrow(Vector3 start, Vector3 end, float arrowHeadSize = 0.2f)
    {
        Vector3 direction = end - start;
        Gizmos.DrawRay(start, direction);

        Vector3 right = Quaternion.LookRotation(direction) * Quaternion.Euler(0, 180 + 30, 0) * new Vector3(0, 0, 1);
        Vector3 left = Quaternion.LookRotation(direction) * Quaternion.Euler(0, 180 - 30, 0) * new Vector3(0, 0, 1);
        Gizmos.DrawRay(start + direction, right.normalized * arrowHeadSize);
        Gizmos.DrawRay(start + direction, left.normalized * arrowHeadSize);
    }

    /// <summary>
    /// Draws a matrix with the origin at the center of the matrix using arrows to represent the axes
    /// </summary>
    /// <param name="matrix">The matrix to draw</param>
    public static void DrawMatrix(Matrix4x4 matrix)
    {
        var center = matrix * new Vector4(0, 0, 0, 1);

        var right = matrix *    new Vector4(1, 0, 0, 1);
        var up = matrix *       new Vector4(0, 1, 0, 1);
        var forward = matrix *  new Vector4(0, 0, 1, 1);

        Gizmos.color = Color.red;
        DrawArrow(center, right);
        Gizmos.color = Color.green;
        DrawArrow(center, up);
        Gizmos.color = Color.blue;
        DrawArrow(center, forward);
    }
}
