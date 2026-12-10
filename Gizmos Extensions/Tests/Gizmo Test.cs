using UnityEngine;

namespace GizmosExtensions.RuntimeGizmos.Tests
{
    public class GizmoTest : MonoBehaviour
    {
        [Header("Shape")]
        [SerializeField] private Gizmo[] shapes;

        [Header("Lines")]
        [SerializeField] private Line[] lines;
        [System.Serializable]
        private class Gizmo
        {
            public Vector3[] points;        
        }
        [System.Serializable]
        private class Line : Gizmo
        {
            [Range(0,1)]
            public float drawProgress;
            public Color color = Color.green;
        }

        [SerializeField] private int number;


        void LateUpdate()
        {
            foreach(var shape in shapes)
            {
                RuntimeGizmosManager.DrawShape(shape.points);
            }

            for (int i = 0; i < lines.Length; i++)
            {
                RuntimeGizmosManager.DrawLine(lines[i].color, lines[i].drawProgress, lines[i].points);
            }
            RuntimeGizmosManager.DrawLine(Gizmex.GetHexagonPoints(transform.position, transform.rotation, 4));
            RuntimeGizmosManager.DrawLine(Gizmex.GetPentagonPoints(transform.position, transform.rotation, 2));
            RuntimeGizmosManager.DrawLine(Gizmex.GetArcPoints(transform.position, transform.rotation, 1, 30, 120));
        }

        void OnDrawGizmos()
        {
            foreach(var shape in shapes)
            {
                Gizmex.DrawShape(Color.black, true, shape.points);
            }
            for (int i = 0; i < lines.Length; i++)
            {
                Gizmex.DrawLine(Color.black, lines[i].points);
            }

            if(Application.isPlaying)
                return;

            Gizmex.DrawHexagon(transform.position, transform.rotation, 4, Color.red);
            Gizmex.DrawPentagon(transform.position, transform.rotation, 2, Color.blue);
            Gizmex.DrawArc(transform.position, transform.rotation, 1, 120, 32, Color.magenta);
            Gizmex.DrawNumber(transform.position + (Vector3.up * 3), number, Color.green);

            Gizmex.DrawArrow(transform.position, transform.rotation, Color.bisque);
        }
    }
}
