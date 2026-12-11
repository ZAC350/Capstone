using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace ChemistryVRLab.Quizzes
{
    // A clipped cylinder keeps the contents' exposed surface level as the tank tilts.
    public sealed class QuizTankContents : MonoBehaviour
    {
        const int Sides = 24;
        readonly List<Vector3> vertices = new List<Vector3>();
        readonly List<int> triangles = new List<int>();
        readonly List<Vector3> rim = new List<Vector3>();
        readonly List<Vector3> clipped = new List<Vector3>();
        Mesh mesh;
        Vector3 lastUp;
        float lastFill = -1;
        Vector3 normal;
        float plane;

        public void Initialize(Color color, bool gas)
        {
            mesh = new Mesh { name = "Tank contents" };
            gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
            var renderer = gameObject.AddComponent<MeshRenderer>();
            var material = QuizVisuals.Material(color, false);
            if (gas) Transparent(material);
            renderer.sharedMaterial = material;
            gameObject.AddComponent<QuizOwnedMaterial>().Owned = material;
        }

        public static void Transparent(Material material)
        {
            LabMaterials.SetTransparent(material);
        }

        public void SetFill(float fraction)
        {
            normal = transform.InverseTransformDirection(Vector3.up).normalized;
            if (Mathf.Abs(lastFill - fraction) < .001f && (normal - lastUp).sqrMagnitude < .00001f) return;
            lastFill = fraction; lastUp = normal;
            vertices.Clear(); triangles.Clear(); rim.Clear();
            float extent = .145f * new Vector2(normal.x, normal.z).magnitude + .205f * Mathf.Abs(normal.y);
            plane = Mathf.Lerp(-extent, extent, Mathf.Clamp01(fraction));
            for (int i = 0; i < Sides && fraction > .0001f; i++)
            {
                float a = i * Mathf.PI * 2 / Sides, b = (i + 1) * Mathf.PI * 2 / Sides;
                var p = new Vector3(Mathf.Cos(a) * .145f, -.205f, Mathf.Sin(a) * .145f);
                var q = new Vector3(Mathf.Cos(b) * .145f, -.205f, Mathf.Sin(b) * .145f);
                var topP = p + Vector3.up * .41f; var topQ = q + Vector3.up * .41f;
                Clip(p, topP, topQ); Clip(p, topQ, q);
                Clip(Vector3.down * .205f, p, q);
                Clip(Vector3.up * .205f, topQ, topP);
            }
            if (rim.Count >= 3)
            {
                Vector3 center = Vector3.zero;
                foreach (var point in rim) center += point;
                center /= rim.Count;
                Vector3 u = Vector3.Cross(normal, Mathf.Abs(normal.y) < .9f ? Vector3.up : Vector3.right).normalized;
                Vector3 v = Vector3.Cross(normal, u);
                rim.Sort((a, b) => Mathf.Atan2(Vector3.Dot(a - center, v), Vector3.Dot(a - center, u))
                    .CompareTo(Mathf.Atan2(Vector3.Dot(b - center, v), Vector3.Dot(b - center, u))));
                for (int i = 0; i < rim.Count; i++) Triangle(center, rim[i], rim[(i + 1) % rim.Count]);
            }
            mesh.Clear(); mesh.SetVertices(vertices); mesh.SetTriangles(triangles, 0); mesh.RecalculateNormals(); mesh.RecalculateBounds();
        }

        void Clip(Vector3 a, Vector3 b, Vector3 c)
        {
            clipped.Clear();
            Edge(a, b); Edge(b, c); Edge(c, a);
            for (int i = 1; i + 1 < clipped.Count; i++) Triangle(clipped[0], clipped[i], clipped[i + 1]);
        }

        void Edge(Vector3 a, Vector3 b)
        {
            float da = Vector3.Dot(normal, a) - plane, db = Vector3.Dot(normal, b) - plane;
            if (da <= 0) clipped.Add(a);
            if ((da < 0 && db > 0) || (da > 0 && db < 0))
            {
                Vector3 point = Vector3.Lerp(a, b, da / (da - db));
                clipped.Add(point);
                if (!rim.Exists(existing => (existing - point).sqrMagnitude < .0000001f)) rim.Add(point);
            }
        }

        void Triangle(Vector3 a, Vector3 b, Vector3 c)
        {
            int start = vertices.Count;
            vertices.Add(a); vertices.Add(b); vertices.Add(c);
            triangles.Add(start); triangles.Add(start + 1); triangles.Add(start + 2);
        }

        void OnDestroy() { if (mesh != null) Destroy(mesh); }
    }
}
