using UnityEngine;

public class Les5 : MonoBehaviour
{
    public Transform A;
    public Transform B;
    public Transform C;
    public Transform D;
    public Line line1;
    public Line line2;
    public Transform intersectionPoint;

    void Update()
    {
        line1.directionVector = A.position - B.position;
        line1.supportVector = A.position;
        line1.directionVector.Normalize();

        line2.directionVector = C.position - D.position;
        line2.supportVector = C.position;
        line2.directionVector.Normalize();

        intersectionPoint.position = line1.IntersectionPoint(line2);
    }
}
