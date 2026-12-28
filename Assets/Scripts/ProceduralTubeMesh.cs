using UnityEngine;

/// <summary>
/// Builds a tube mesh from code with the Mesh API: a circle is swept along a Bezier curve.
/// Step 1 places rings of vertices, step 2 connects neighbouring rings with triangles.
/// </summary>
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer), typeof(BezierCurve))]
public class ProceduralTubeMesh : MonoBehaviour
{
    [SerializeField] private int lengthSegments = 30;  // pieces along the curve - road
    [SerializeField] private int radialSegments = 12;  // sides of the circle
    [SerializeField] private float radius = 0.08f; // diameter of curve 

    private void Start()
    {
        GetComponent<MeshFilter>().mesh = BuildTube(GetComponent<BezierCurve>());
    }

    private Mesh BuildTube(BezierCurve curve)
    {
        // +1: the first and last vertex of a ring share a position but need different UVs (seam).
        int vertsPerRing = radialSegments + 1;
        int vertexCount = (lengthSegments + 1) * vertsPerRing;

        Vector3[] vertices = new Vector3[vertexCount]; // where we are points
        Vector3[] normals = new Vector3[vertexCount];
        Vector2[] uvs = new Vector2[vertexCount];
        int[] triangles = new int[lengthSegments * radialSegments * 6]; // 2 triangles per quad

        // Step 1: one ring of vertices at every step of the curve
        int v = 0;
        for (int ring = 0; ring <= lengthSegments; ring++)
        {
            float t = (float)ring / lengthSegments;
            Vector3 center = curve.EvaluateLocal(t);
            Vector3 tangent = curve.EvaluateTangentLocal(t);

            // Two axes perpendicular to the curve direction: the plane of the circle.
            // (Works because our curve never points straight up.)
            Vector3 side = Vector3.Cross(Vector3.up, tangent).normalized;
            Vector3 up = Vector3.Cross(tangent, side);

            for (int j = 0; j <= radialSegments; j++)
            {
                float u = (float)j / radialSegments;
                float angle = u * 2f * Mathf.PI;
                Vector3 outward = Mathf.Cos(angle) * side + Mathf.Sin(angle) * up;

                vertices[v] = center + outward * radius;
                normals[v] = outward;            // the normal points away from the center
                uvs[v] = new Vector2(u, t * 6f); // the texture repeats 6 times along the tube
                v++;
            }
        }

        // Step 2: connect each ring with the next one, two triangles per quad
        int i = 0;
        for (int ring = 0; ring < lengthSegments; ring++)
        {
            for (int j = 0; j < radialSegments; j++)
            {
                int a = ring * vertsPerRing + j; // this ring
                int b = a + 1;
                int c = a + vertsPerRing;        // same position on the next ring
                int d = c + 1;

                // Clockwise order = front face in Unity, so the outside is visible
                triangles[i++] = a; triangles[i++] = b; triangles[i++] = c;
                triangles[i++] = b; triangles[i++] = d; triangles[i++] = c;
            }
        }

        Mesh mesh = new Mesh { name = "ProceduralLEDTube" };
        mesh.vertices = vertices;
        mesh.normals = normals;
        mesh.uv = uvs;
        mesh.triangles = triangles;
        return mesh;
    }
}
