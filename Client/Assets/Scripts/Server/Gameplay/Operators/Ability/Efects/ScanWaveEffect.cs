
using UnityEngine;

namespace LostIsland.Operators
{


    public class ScanWaveEffect : MonoBehaviour
    {
        private static readonly int ScanRadiusId = Shader.PropertyToID("_ScanRadius");
        private static readonly int LengthId = Shader.PropertyToID("_Length");

        private static readonly int ProgressId = Shader.PropertyToID("_Progress");



        [Header("Wave")]
        [SerializeField] private Renderer waveRenderer;
        [SerializeField, Min(0.1f)] private float duration = 1.0f;
        [SerializeField, Min(1)] private int waveCount = 2;
        [SerializeField] private float waveY = 0.05f;

        [Header("Arrow")]
        [SerializeField] private LineRenderer arrowRenderer;
        [SerializeField] float arrowwidth = 0.6f;        // _ArrowSize ile aynı olsun
        [SerializeField, Range(8, 64)] private int pointCount = 28;
        [SerializeField] float arrowStartOffset = 0.8f;  // oyuncunun içinden başlamasın
        [SerializeField] float arrowMinLength = 0.05f;
        [SerializeField, Range(0f, 0.5f)] private float arcAmount = 0.12f;
        [SerializeField] private float zigAmp = 0.5f;
        [SerializeField] private float zigWavelength = 5f;
        [SerializeField] private float arrowY = 0.08f;



        [Header("Arrow - Timing")]
        [SerializeField] private float arrowSeconds = 2.5f;
        [SerializeField] private float growSeconds = 0.5f;


        private Material waveMat;
        private MaterialPropertyBlock arrowMpb;
        private float time;
        private float lifetime;

        private float arrowStartTime;

        private bool playing;
        private bool arrowPlaying;





        public static ScanWaveEffect Spawn(ScanWaveEffect prefab, Vector3 center, float radius, Vector3? targetPos)
        {
            Vector3 pos = new Vector3(center.x, center.y + 0.05f, center.z);
            ScanWaveEffect fx = Instantiate(prefab, pos, Quaternion.Euler(90f, 0f, 0f));
            fx.Play(radius, targetPos);
            return fx;
        }
        private void Awake()
        {
            arrowMpb = new MaterialPropertyBlock();

            if (arrowRenderer != null)
            {
                arrowRenderer.useWorldSpace = true;
                arrowRenderer.alignment = LineAlignment.TransformZ;
                arrowRenderer.textureMode = LineTextureMode.Stretch;

                arrowRenderer.widthMultiplier = arrowwidth;

                arrowRenderer.transform.rotation =
                    Quaternion.Euler(-90f, 0f, 0f);

                arrowRenderer.shadowCastingMode =
                    UnityEngine.Rendering.ShadowCastingMode.Off;

                arrowRenderer.receiveShadows = false;

                arrowRenderer.enabled = false;
            }
        }
        public void Play(float radius, Vector3? targetPos)
        {
            Transform w = waveRenderer.transform;
            w.localPosition = new Vector3(0f, waveY, 0f);


            float diameter = radius * 2f;
            w.localScale = new Vector3(diameter, diameter, 1f);

            // .material kopya oluşturur, ortak asset'e dokunmaz.
            waveMat = waveRenderer.material;
            waveMat.SetFloat(ScanRadiusId, 0f);


            bool showArrow = targetPos.HasValue && SetupArrow(targetPos.Value);
            if (arrowRenderer != null)
                arrowRenderer.enabled = showArrow;

            arrowPlaying = showArrow;
            arrowStartTime = 0f;



            lifetime = duration * waveCount;

            if (showArrow) lifetime = Mathf.Max(lifetime, arrowSeconds);



            time = 0f;
            playing = true;
        }

        private bool SetupArrow(Vector3 target)
        {
            Vector3 from = transform.position;
            Vector3 to = target;

            
             from.y = arrowY;
            to.y = from.y;


            Vector3 dir = to - from;
            float dist = dir.magnitude;

            if (dist < arrowStartOffset + arrowMinLength) return false;


            dir /= dist;
            Vector3 start = from + dir * arrowStartOffset;

            float span = dist - arrowStartOffset;


            Vector3 side = Vector3.Cross(Vector3.up, dir).normalized;

            float arc = span * arcAmount;
            float amp = zigAmp * Mathf.Clamp01(span / 3f);
            float waves = span / Mathf.Max(zigWavelength, 0.01f);


            arrowRenderer.positionCount = pointCount;

            float totalLength = 0f;


            Vector3 previous = start;


            for (int i = 0; i < pointCount; i++)
            {
                float t = i / (float)(pointCount - 1);


                float envelope = Mathf.Sin(t * Mathf.PI);

                float offset = envelope * (arc + Mathf.Sin(t * waves * Mathf.PI * 2f) * amp);


                Vector3 point = Vector3.Lerp(start, to, t) + side * offset;

                point.y = from.y;

                arrowRenderer.SetPosition(i, point);


                if (i > 0)
                    totalLength += Vector3.Distance(previous, point);


                previous = point;

            }



            arrowRenderer.GetPropertyBlock(arrowMpb);
            arrowMpb.SetFloat(LengthId, totalLength);
            arrowMpb.SetFloat("_ProgressId", 0f);
            arrowRenderer.SetPropertyBlock(arrowMpb);

            arrowStartTime = 0;
            return true;
        }

        private void Update()
        {
            if (!playing) return;

            time += Time.deltaTime;
            float progress = time / duration;

            if (progress < waveCount)
            {
                float t = progress % 1f;
                float eased = 1f - (1f - t) * (1f - t);
                waveMat.SetFloat(ScanRadiusId, eased);
            }
            else if (waveRenderer.enabled)
            {
                waveRenderer.enabled = false;
            }

            if (arrowPlaying)
            {
                float arrowTime = time - arrowStartTime;

                if (arrowTime >= arrowSeconds)
                {
                    arrowRenderer.enabled = false;
                    arrowPlaying = false;
                }
                else
                {
                    float g = Mathf.Clamp01(arrowTime / growSeconds);

                    // Ease-out
                    g = 1f - (1f - g) * (1f - g);

                    arrowRenderer.GetPropertyBlock(arrowMpb);

                    arrowMpb.SetFloat( ProgressId, g * 1.2f);

                    arrowRenderer.SetPropertyBlock(arrowMpb);
                }

            }



            if (time >= lifetime)
                Destroy(gameObject);





        }
        private void OnDestroy()
        {
            if (waveMat != null) Destroy(waveMat);
        }

    }
}