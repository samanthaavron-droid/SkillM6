using System;
using UnityEngine;

[Serializable]
public struct Matrix2x2
{
    public Vector2 I, J;
    public readonly float Determinant => I.x * J.y - I.y * J.x;
    public Matrix2x2(float m00, float m01, float m10, float m11)
    {
        this.I.x = m00;
        this.J.x = m01;
        this.I.y = m10;
        this.J.y = m11;
    }
    public static Vector2 operator *(Matrix2x2 m, Vector2 v)
    {
        return new Vector2()
        {
            x = v.x * m.I.x + v.y * m.J.x,
            y = v.x * m.I.y + v.y * m.J.y,
        };
    }
    public static Vector3 operator *(Matrix2x2 m, Vector3 v)
    {
        return new Vector3()
        {
            x = v.x * m.I.x + v.y * m.J.x,
            y = v.x * m.I.y + v.y * m.J.y,
            z = 0
        };
    }
}