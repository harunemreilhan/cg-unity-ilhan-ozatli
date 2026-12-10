using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer), typeof(BezierCurve))]
public class ProceduralTubeMesh : MonoBehaviour
{
    [SerializeField] private int lengthSegments = 30;
    [SerializeField] private int radialSegments = 12;
    [SerializeField] private float radius = 0.08f;

    void Start()
    {
        GenerateTube();
    }

    void GenerateTube()
    {
        BezierCurve curve = GetComponent<BezierCurve>();
        int ringCount = lengthSegments + 1;
        int vertsPerRing = radialSegments + 1;

        Vector3[] vertices = new Vector3[ringCount * vertsPerRing];
        Vector3[] normals = new Vector3[vertices.Length];
        Vector2[] uvs = new Vector2[vertices.Length];
        int[] triangles = new int[lengthSegments * radialSegments * 6];

        for (int i = 0; i < ringCount; i++)
        {
            float t = (float)i / lengthSegments;
            Vector3 center = curve.EvaluateLocal(t);
            Vector3 tangent = curve.EvaluateTangentLocal(t);
            Vector3 refUp = Mathf.Abs(Vector3.Dot(tangent, Vector3.up)) > 0.95f ? Vector3.right : Vector3.up;
            Vector3 binormal = Vector3.Cross(refUp, tangent).normalized;
            Vector3 normal = Vector3.Cross(tangent, binormal).normalized;

            for (int j = 0; j < vertsPerRing; j++)
            {
                float u = (float)j / radialSegments;
                float angle = u * Mathf.PI * 2f;
                Vector3 radialDir = Mathf.Cos(angle) * binormal + Mathf.Sin(angle) * normal;

                int idx = i * vertsPerRing + j;
                vertices[idx] = center + radialDir * radius;
                normals[idx] = radialDir.normalized;
                uvs[idx] = new Vector2(u, t * 6f);
            }
        }

        int ti = 0;
        for (int i = 0; i < lengthSegments; i++)
        {
            int rowA = i * vertsPerRing;
            int rowB = (i + 1) * vertsPerRing;
            for (int j = 0; j < radialSegments; j++)
            {
                int a = rowA + j, b = rowA + j + 1, c = rowB + j, d = rowB + j + 1;
                triangles[ti++] = a; triangles[ti++] = b; triangles[ti++] = c;
                triangles[ti++] = b; triangles[ti++] = d; triangles[ti++] = c;
            }
        }

        Mesh mesh = new Mesh { name = "ProceduralLEDTube" };
        mesh.vertices = vertices;
        mesh.normals = normals;
        mesh.uv = uvs;
        mesh.triangles = triangles;
        mesh.RecalculateBounds();
        GetComponent<MeshFilter>().mesh = mesh;
    }
}