using UnityEngine;
using UnityEngine.UI;

public class CountdownRing : MaskableGraphic
{
    [SerializeField, Range(0.005f, 0.2f)] private float thickness = 0.035f;
    private const int Segments = 96;

    protected override void OnPopulateMesh(VertexHelper mesh)
    {
        mesh.Clear();
        Rect rect = rectTransform.rect;
        Vector2 center = rect.center;
        float radius = Mathf.Min(rect.width, rect.height) * 0.5f;
        float inner = radius * (1f - thickness);
        Color32 tint = color;

        for (int i = 0; i <= Segments; i++)
        {
            float angle = i * Mathf.PI * 2f / Segments;
            Vector2 direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
            mesh.AddVert(center + direction * inner, tint, Vector2.zero);
            mesh.AddVert(center + direction * radius, tint, Vector2.zero);
            if (i == Segments) continue;
            int index = i * 2;
            mesh.AddTriangle(index, index + 1, index + 3);
            mesh.AddTriangle(index, index + 3, index + 2);
        }
    }
}
