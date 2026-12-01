using UnityEngine;

public class Line : MonoBehaviour
{
    public Vector3 supportVector;
    public Vector3 directionVector;
    private LineRenderer line;
    public float paremeter;
    void Start()
    {
        line = GetComponentInChildren<LineRenderer>();
    }

    void Update()
    {
        directionVector.Normalize();
        line.SetPosition(0, supportVector - 20 * directionVector);
        line.SetPosition(1, supportVector + 20 * directionVector);
    }
    public Vector3 IntersectionPoint(Line line)
    {
        Matrix2x2 matrix = new(directionVector.x, -line.directionVector.x, directionVector.y, -line.directionVector.y);
        float determinant = matrix.Determinant;

        if (determinant == 0)
        {
            return Vector3.zero;
        }

        float a = line.supportVector.x - supportVector.x;
        float b = line.supportVector.y - supportVector.y;
        float c = -line.directionVector.x;
        float d = -line.directionVector.y;

        Matrix2x2 leftMatrix = new(a, b, c, d);
        float t1 = leftMatrix.Determinant / determinant;

        Vector3 intersectionPoint = supportVector + t1 * directionVector;

        return intersectionPoint;
    }
}
