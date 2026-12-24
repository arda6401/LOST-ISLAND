using System.Collections;
using LostIsland.Combat;
using LostIsland.Match;
using Mirror;
using TMPro;
using UnityEngine;


namespace LostIsland.UI
{

    public class WaitUI : MonoBehaviour
    {
        [Header("Panels")]
        [SerializeField] private GameObject WaitPanel;
        [SerializeField] private GameObject CounterPanel;

        [Header("Wait lobi data")]
        [SerializeField] private TextMeshProUGUI WaitLabel;
        [SerializeField] private TextMeshProUGUI CountLabel;
        [SerializeField] private Color inRoomColor = new Color32(0x4C, 0x96, 0x62, 255);
        [SerializeField] private float dotInterval = 0.4f;


        [Header("Counter")]
        [SerializeField] private TMP_Text CounterLabel;
        [SerializeField] private float pulseDuration = 0.2f;
        [SerializeField] private float pulseScale = 1.35f;
        [SerializeField] private Color normalColor = Color.white;
        [SerializeField] private Color warningColor = new Color32(255, 155, 45, 255);
        [SerializeField] private Color finalColor = new Color32(255, 65, 55, 255);
        [SerializeField] private float startDuration = 0.65f;

        [Header("Countdown effects")]
        [SerializeField] private float ringDiameter = 180f;
        [SerializeField] private float ringDuration = 0.55f;
        [SerializeField] private float ringExpansion = 1.7f;
        [SerializeField] private float tiltAngle = 8f;

        private Coroutine dotsRoutine;
        private bool counting = false;
        private int lastShownSecond = -1;
        private Vector3 counterBaseScale;
        private Quaternion counterBaseRotation;
        private CountdownRing ring;
        private float pulseAge;
        private float startAge;
        private bool showingStart;
        private int MinPlayers => MatchManager.Instance.GetMinPlayer;

        private void Awake()
        {
            counterBaseScale = CounterLabel.rectTransform.localScale;
            counterBaseRotation = CounterLabel.rectTransform.localRotation;
            var ringObject = new GameObject("Countdown Ring", typeof(RectTransform), typeof(CanvasRenderer), typeof(CountdownRing));
            var ringRect = (RectTransform)ringObject.transform;
            ringRect.SetParent(CounterLabel.rectTransform, false);
            ringRect.anchorMin = ringRect.anchorMax = new Vector2(0.5f, 0.5f);
            ringRect.pivot = new Vector2(0.5f, 0.5f);
            ringRect.anchoredPosition = Vector2.zero;
            ringRect.sizeDelta = Vector2.one * ringDiameter;
            ring = ringObject.GetComponent<CountdownRing>();
            ring.raycastTarget = false;
            ring.gameObject.SetActive(false);
        }


        private void Start()
        {
            StartDots();
            PlayerRegistry.Changed += Refresh;             // senin event adın
            Refresh();
            var matchManager = MatchManager.Instance;
            if (matchManager != null)
            {
                matchManager.StateChanged += OnMatchStateChanged;
                OnMatchStateChanged(matchManager.State);
            }
        }
        private void OnDisable()
        {
            PlayerRegistry.Changed -= Refresh;
            if (MatchManager.Instance != null)
                MatchManager.Instance.StateChanged -= OnMatchStateChanged;
            StopDots();
        }

        private void OnMatchStateChanged(MatchState matchState)
        {
            switch (matchState)
            {
                case MatchState.Waiting:
                    ResetCounterAnimation();
                    CounterPanel.SetActive(false);
                    WaitPanel.SetActive(true);
                    StartDots();
                    counting = false;
                    break;
                case MatchState.Countdown:
                    ResetCounterAnimation();
                    CounterPanel.SetActive(true);
                    WaitPanel.SetActive(false);
                    lastShownSecond = -1;
                    counting = true;
                    StopDots();
                    break;
                case MatchState.InProgress:
                    bool wasCounting = counting;
                    counting = false;
                    StopDots();
                    WaitPanel.SetActive(false);
                    if (wasCounting)
                    {
                        showingStart = true;
                        startAge = 0f;
                        CounterPanel.SetActive(true);
                        CounterLabel.text = "BAŞLA!";
                        CounterLabel.color = normalColor;
                        AnimateRing(0f, normalColor, true);
                    }
                    else CounterPanel.SetActive(false);
                    break;
                default:
                    ResetCounterAnimation();
                    CounterPanel.SetActive(false);
                    WaitPanel.SetActive(false);
                    counting = false;
                    StopDots();
                    break;
            }
        }


        private void Update()
        {
            if (showingStart)
            {
                startAge += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(startAge / Mathf.Max(0.01f, startDuration));
                float pop = 1f + 0.35f * Mathf.Exp(-t * 7f);
                CounterLabel.rectTransform.localScale = counterBaseScale * pop;
                CounterLabel.rectTransform.localRotation = counterBaseRotation;
                Color color = normalColor;
                color.a *= 1f - t * t;
                CounterLabel.color = color;
                AnimateRing(t, normalColor, true);
                if (t >= 1f)
                {
                    showingStart = false;
                    CounterPanel.SetActive(false);
                    ResetCounterAnimation();
                }
                return;
            }
            if (!counting) return;

            double remaining = MatchManager.Instance.CountdownEndTime - NetworkTime.time;
            int sec = Mathf.Max(0, Mathf.CeilToInt((float)remaining));

            if (sec != lastShownSecond)
            {
                lastShownSecond = sec;
                CounterLabel.text = sec.ToString();
                pulseAge = 0f;
            }

            float pulse = Mathf.Clamp01(pulseAge / Mathf.Max(0.01f, pulseDuration));
            float eased = 1f - (1f - pulse) * (1f - pulse);
            CounterLabel.rectTransform.localScale = counterBaseScale * Mathf.Lerp(pulseScale, 1f, eased);
            float tilt = tiltAngle * Mathf.Exp(-pulseAge * 12f) * Mathf.Cos(pulseAge * 22f);
            CounterLabel.rectTransform.localRotation = counterBaseRotation * Quaternion.Euler(0f, 0f, tilt);
            CounterLabel.color = sec <= 3
                ? Color.Lerp(warningColor, finalColor, (3 - sec) / 2f)
                : normalColor;
            AnimateRing(pulseAge / Mathf.Max(0.01f, ringDuration), CounterLabel.color, false);
            pulseAge += Time.unscaledDeltaTime;
        }

        private void AnimateRing(float progress, Color tint, bool startBurst)
        {
            float t = Mathf.Clamp01(progress);
            ring.gameObject.SetActive(t < 1f);
            if (t >= 1f) return;

            float expansion = startBurst ? ringExpansion * 1.5f : ringExpansion;
            float size = Mathf.Lerp(0.7f, expansion, 1f - (1f - t) * (1f - t));
            ring.rectTransform.localScale = Vector3.one * size;
            tint.a *= (1f - t) * 0.8f;
            ring.color = tint;
        }

        private void ResetCounterAnimation()
        {
            showingStart = false;
            pulseAge = 0f;
            CounterLabel.rectTransform.localScale = counterBaseScale;
            CounterLabel.rectTransform.localRotation = counterBaseRotation;
            CounterLabel.color = normalColor;
            if (ring != null) ring.gameObject.SetActive(false);
        }
        private void StartDots()
        {
            StopDots();
            dotsRoutine = StartCoroutine(DotsRoutine());
        }

        private void StopDots()
        {
            if (dotsRoutine != null)
            {
                StopCoroutine(dotsRoutine);
                dotsRoutine = null;
            }
            if (WaitLabel != null) WaitLabel.maxVisibleCharacters = int.MaxValue;
        }
        private IEnumerator DotsRoutine()
        {
            WaitLabel.text = "Oyuncular bekleniyor...";
            WaitLabel.ForceMeshUpdate();
            int baseLen = WaitLabel.textInfo.characterCount - 3;

            var wait = new WaitForSecondsRealtime(dotInterval);
            int dots = 1;
            while (true)
            {
                WaitLabel.maxVisibleCharacters = baseLen + dots;
                dots = dots % 3 + 1;
                yield return wait;
            }
        }
        private void Refresh() => SetCount(PlayerRegistry.Count);
        private void SetCount(int current)
        {
            current = Mathf.Clamp(current, 0, MinPlayers);


            string full = ColorUtility.ToHtmlStringRGBA(inRoomColor);
            // string empty = ColorUtility.ToHtmlStringRGBA(emptyColor);


            CountLabel.text = $"<color=#{full}>{current}</color>/{MinPlayers}";
        }
    }
}
