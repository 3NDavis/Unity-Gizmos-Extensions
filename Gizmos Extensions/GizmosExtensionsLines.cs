using UnityEngine;

namespace GizmosExtensions
{
    public partial class Gizmex : Debug
    {
        public static void DrawLine(Color color, params Vector3[] points)
        {
            for (int i = 0; i < points.Length - 1; i++)
            {
                DrawLine(points[i], points[i+1], color);
            }
        }

        public static void DrawArrow(Vector3 startPosition, Vector3 endPosition, Color color)
        {
            DrawLine(startPosition, endPosition, Color.black);

            Vector3 delta = endPosition - startPosition;
            var rotation = Quaternion.FromToRotation(Vector3.up, delta).eulerAngles;
            var quatrotation = Quaternion.Euler(rotation.x, rotation.y, rotation.z + 90);
            Vector3 ninetyPercent = startPosition + (delta * .8f);
            DrawTriangle(ninetyPercent, quatrotation, delta.magnitude * .2f, color);
        }

        public static void DrawArrow(Vector3 startPosition, Vector3 direction, float disance, Color color)
        {
            DrawArrow(startPosition, startPosition + (direction.normalized * disance), color);
        }

        public static void DrawArrow(Vector3 startPosition, Quaternion rotation, float disance, Color color)
        {
            DrawArrow(startPosition, startPosition + (rotation * (Vector3.up * disance)), color);
        }

        public static void DrawArrow(Vector3 startPosition, Quaternion rotation, Color color)
        {
            DrawArrow(startPosition, startPosition + (rotation * Vector3.up), color);
        }

        public static void DrawLine(Vector3 startPosition, Quaternion rotation, Color color)
        {
            DrawLine(startPosition, startPosition + (rotation * Vector3.up), color);
        }

    }
}