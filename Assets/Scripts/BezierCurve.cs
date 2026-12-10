using UnityEngine;

public class BezierCurve : MonoBehaviour
{

    public Vector3[] controlPoints = new Vector3[]
    {
        new Vector3(-6f, 2.5f, -5f),
        new Vector3(-6f, 3.0f,  6f),
        new Vector3( 6f, 3.0f,  6f),
        new Vector3( 6f, 2.5f, -5f)
    };

    public Vector3 EvaluateWorld(float t)
    {
        t = Mathf.Clamp01(t);
        Vector3[] pts = (Vector3[])controlPoints.Clone();

        for (int level = pts.Length - 1; level > 0; level--)
        {
            for (int i = 0; i < level; i++)
            {
                pts[i] = Vector3.Lerp(pts[i], pts[i + 1], t);
            }
        }
        return transform.TransformPoint(pts[0]);
    }
    private void OnDrawGizmos()
    {
        if (controlPoints == null || controlPoints.Length < 2) return;

        Gizmos.color = Color.yellow;
        for (int i = 0; i < controlPoints.Length; i++)
        {
            Gizmos.DrawSphere(transform.TransformPoint(controlPoints[i]), 0.2f);
        }

        Gizmos.color = Color.cyan;
        Vector3 prev = EvaluateWorld(0f);
        for (int i = 1; i <= 30; i++)
        {
            Vector3 curr = EvaluateWorld(i / 30f);
            Gizmos.DrawLine(prev, curr);
            prev = curr;
        }
    }
    public Vector3 EvaluateLocal(float t)
    {
        t = Mathf.Clamp01(t);
        Vector3[] pts = (Vector3[])controlPoints.Clone();
        for (int level = pts.Length - 1; level > 0; level--)
            for (int i = 0; i < level; i++)
                pts[i] = Vector3.Lerp(pts[i], pts[i + 1], t);
        return pts[0];
    }

    public Vector3 EvaluateTangentLocal(float t)
    {
        Vector3 p0 = EvaluateLocal(t - 0.001f);
        Vector3 p1 = EvaluateLocal(t + 0.001f);
        return (p1 - p0).normalized; // Eğrinin o noktadaki gidiş yönü (teğet)
    }

}

