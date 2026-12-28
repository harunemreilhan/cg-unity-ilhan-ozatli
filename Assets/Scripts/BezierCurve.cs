using UnityEngine;

/// <summary>
/// Bezier curve evaluated with De Casteljau's algorithm.
/// Used twice in the scene: CameraRail (camera tour) and CeilingLEDTube (procedural mesh).
/// </summary>
public class BezierCurve : MonoBehaviour
{
    public Vector3[] controlPoints =
    {
        new Vector3(-6f, 2.5f, -5f),
        new Vector3(-6f, 3.0f,  6f),
        new Vector3( 6f, 3.0f,  6f),
        new Vector3( 6f, 2.5f, -5f)
    };

    /// <summary>Point on the curve in local space. t = 0 is the start, t = 1 is the end.</summary>
    public Vector3 EvaluateLocal(float t)
    {
        t = Mathf.Clamp01(t);
        Vector3[] points = (Vector3[])controlPoints.Clone();

        // De Casteljau: Lerp every neighbouring pair, so 4 points -> 3 -> 2 -> 1.
        for (int count = points.Length - 1; count > 0; count--)
        {
            for (int i = 0; i < count; i++)
                points[i] = Vector3.Lerp(points[i], points[i + 1], t);
        }

        return points[0]; // the last remaining point lies on the curve
    }

    /// <summary>The same point in world space (local -> world with the Model matrix).</summary>
    public Vector3 EvaluateWorld(float t)
    {
        return transform.TransformPoint(EvaluateLocal(t));
    }

    /// <summary>Direction of the curve at t, from two points very close to each other.</summary>
    public Vector3 EvaluateTangentLocal(float t)
    {
        return (EvaluateLocal(t + 0.001f) - EvaluateLocal(t - 0.001f)).normalized;
    }

    // Editor only: draws the control points (yellow) and the curve (cyan) in the Scene view.
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        foreach (Vector3 point in controlPoints)
            Gizmos.DrawSphere(transform.TransformPoint(point), 0.2f);

        Gizmos.color = Color.cyan;
        for (int i = 0; i < 30; i++)
            Gizmos.DrawLine(EvaluateWorld(i / 30f), EvaluateWorld((i + 1) / 30f));
    }
}
