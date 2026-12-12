using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(LineRenderer))]
public class TrackArrowLine : MonoBehaviour
{
    [Header("Şekil")]
    [SerializeField] float width = 0.6f;                 // materyaldeki _ArrowSize ile aynı
    [SerializeField, Range(8, 64)] int pointCount = 28;
    [SerializeField] float startOffset = 0.8f;           // oyuncunun içinden başlamasın
    [SerializeField] float minLength = 0.5f;             // bundan kısaysa çizme
    [SerializeField, Range(0f, 0.5f)] float arcAmount = 0.12f;   // yay: mesafenin oranı
    [SerializeField] float zigAmp = 0.5f;
    [SerializeField] float zigWavelength = 5f;
    [SerializeField] float y = 0.08f;

    [Header("Zamanlama")]
    [SerializeField] float growSeconds = 0.5f;           // okun hedefe uzanma süresi
    [SerializeField] float showSeconds = 2.5f;           // toplam görünme süresi

    [Header("Fare testi")]
    [SerializeField] bool mouseTest;
    [SerializeField] Transform testOrigin;

    public float ShowSeconds => showSeconds;

    static readonly int LengthId = Shader.PropertyToID("_Length");
    static readonly int ProgressId = Shader.PropertyToID("_Progress");

    LineRenderer line;
    MaterialPropertyBlock mpb;
    float startTime;

    void Awake()
    {
        line = GetComponent<LineRenderer>();
        mpb = new MaterialPropertyBlock();

        transform.rotation = Quaternion.Euler(-90f, 0f, 0f);   // çizgi yere yatsın
        line.useWorldSpace = true;
        line.alignment = LineAlignment.TransformZ;
        line.textureMode = LineTextureMode.Stretch;
        line.widthMultiplier = width;
        line.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        line.receiveShadows = false;
        line.enabled = false;
    }

    // from: başlangıç noktası, to: hedef nokta (dünya koordinatı)
    public bool Show(Vector3 from, Vector3 to)
    {
        from.y = y; to.y = y;

        Vector3 dir = to - from;
        float dist = dir.magnitude;
        if (dist < startOffset + minLength) { Hide(); return false; }
        dir /= dist;

        Vector3 a = from + dir * startOffset;
        float span = dist - startOffset;
        Vector3 side = Vector3.Cross(Vector3.up, dir);

        float arc = span * arcAmount;
        float amp = zigAmp * Mathf.Clamp01(span / 3f);      // kısa mesafede zikzak azalsın
        float waves = span / zigWavelength;

        line.positionCount = pointCount;

        float total = 0f;
        Vector3 prev = a;
        for (int i = 0; i < pointCount; i++)
        {
            float t = i / (float)(pointCount - 1);
            float env = Mathf.Sin(t * Mathf.PI);            // uçlarda 0: başa ve hedefe oturur
            float off = env * (arc + Mathf.Sin(t * waves * Mathf.PI * 2f) * amp);

            Vector3 p = Vector3.Lerp(a, to, t) + side * off;
            p.y = y;
            line.SetPosition(i, p);

            if (i > 0) total += Vector3.Distance(prev, p);
            prev = p;
        }

        SetFloats(total, 0f);
        startTime = Time.time;
        line.enabled = true;
        return true;
    }

    public void Hide() => line.enabled = false;

    void Update()
    {
        if (mouseTest) HandleMouseTest();
        if (!line.enabled) return;

        float t = Time.time - startTime;
        if (t >= showSeconds) { Hide(); return; }

        float g = Mathf.Clamp01(t / growSeconds);
        g = 1f - (1f - g) * (1f - g);                       // ease-out
        line.GetPropertyBlock(mpb);
        mpb.SetFloat(ProgressId, g * 1.2f);                 // 1.2: uç tamamen açılsın
        line.SetPropertyBlock(mpb);
    }

    void SetFloats(float length, float progress)
    {
        line.GetPropertyBlock(mpb);
        mpb.SetFloat(LengthId, length);
        mpb.SetFloat(ProgressId, progress);
        line.SetPropertyBlock(mpb);
    }

    void HandleMouseTest()
    {
        if (Mouse.current == null || testOrigin == null) return;
        if (!Mouse.current.leftButton.wasPressedThisFrame) return;

        Camera cam = Camera.main;
        if (cam == null) return;

        Ray ray = cam.ScreenPointToRay(Mouse.current.position.ReadValue());
        var ground = new Plane(Vector3.up, new Vector3(0f, y, 0f));
        if (ground.Raycast(ray, out float enter))
            Show(testOrigin.position, ray.GetPoint(enter));
    }
}