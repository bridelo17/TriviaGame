using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TriviaJuiceEffects : MonoBehaviour
{
    [Header("Screen Flash Overlay")]
    public Image flashOverlayImage; // Full-screen Image with Raycast Target = OFF, starts transparent
    [Range(0.05f, 0.6f)] public float flashMaxAlpha = 0.28f;
    [Range(0.1f, 1.5f)] public float flashFadeDuration = 0.45f;

    [Header("Timer Pulse (5s & Under)")]
    public RectTransform timerRectTransform;
    public float pulsePeakScale = 1.22f;
    public float pulseReturnSpeed = 10f;

    [Header("Floating Score Popups")]
    public RectTransform popupParent; // Usually your main Canvas RectTransform
    public RectTransform team1PopupAnchor;
    public RectTransform team2PopupAnchor;
    public TMP_FontAsset popupFont;
    public float popupFontSize = 34f;
    public float popupFloatDistance = 55f;
    public float popupDuration = 0.85f;

    private Coroutine flashRoutine;
    private int lastPulsedSecond = -1;

    private static readonly Color CorrectFlashColor = new Color(0.09f, 0.64f, 0.29f, 1f);
    private static readonly Color WrongFlashColor = new Color(0.86f, 0.15f, 0.15f, 1f);
    private static readonly Color TimeUpFlashColor = new Color(0.92f, 0.45f, 0.05f, 1f);

    private static readonly Color PositivePopupColor = new Color(0.29f, 0.92f, 0.52f, 1f);
    private static readonly Color NegativePopupColor = new Color(0.98f, 0.36f, 0.36f, 1f);
    private static readonly Color NeutralPopupColor = new Color(0.80f, 0.84f, 0.90f, 1f);

    private void Awake()
    {
        if (flashOverlayImage != null)
        {
            flashOverlayImage.raycastTarget = false;
            Color c = flashOverlayImage.color;
            flashOverlayImage.color = new Color(c.r, c.g, c.b, 0f);
        }

        if (popupParent == null && flashOverlayImage != null)
        {
            popupParent = flashOverlayImage.canvas != null
                ? flashOverlayImage.canvas.GetComponent<RectTransform>()
                : null;
        }
    }

    private void Update()
    {
        if (timerRectTransform != null)
        {
            timerRectTransform.localScale = Vector3.Lerp(
                timerRectTransform.localScale,
                Vector3.one,
                Time.deltaTime * pulseReturnSpeed
            );
        }
    }

    public void ResetTimerPulseTracker()
    {
        lastPulsedSecond = -1;
        if (timerRectTransform != null)
            timerRectTransform.localScale = Vector3.one;
    }

    public void NotifyTimerTick(float timeRemaining)
    {
        int wholeSec = Mathf.CeilToInt(timeRemaining);
        if (wholeSec > 0 && wholeSec <= 5 && wholeSec != lastPulsedSecond)
        {
            lastPulsedSecond = wholeSec;
            if (timerRectTransform != null)
            {
                timerRectTransform.localScale = Vector3.one * pulsePeakScale;
            }
        }
    }

    public void FlashCorrect()
    {
        TriggerFlash(CorrectFlashColor);
    }

    public void FlashWrong()
    {
        TriggerFlash(WrongFlashColor);
    }

    public void FlashTimeUp()
    {
        TriggerFlash(TimeUpFlashColor);
    }

    public void SpawnScoreDeltaPopup(int teamNumber, int delta)
    {
        RectTransform anchor = (teamNumber == 1) ? team1PopupAnchor : team2PopupAnchor;
        if (anchor == null) return;

        Transform parent = popupParent != null ? popupParent : anchor.parent;
        if (parent == null) return;

        GameObject popupObj = new GameObject($"ScorePopup_{delta}", typeof(RectTransform), typeof(TextMeshProUGUI));
        popupObj.transform.SetParent(parent, worldPositionStays: false);

        RectTransform rt = popupObj.GetComponent<RectTransform>();
        rt.position = anchor.position;
        rt.anchoredPosition += new Vector2(0f, -24f);
        rt.sizeDelta = new Vector2(180f, 50f);

        TextMeshProUGUI tmp = popupObj.GetComponent<TextMeshProUGUI>();
        tmp.text = delta > 0 ? $"+{delta}" : delta.ToString();
        tmp.fontSize = popupFontSize;
        tmp.fontStyle = FontStyles.Bold;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.raycastTarget = false;

        if (popupFont != null)
            tmp.font = popupFont;

        if (delta > 0)
            tmp.color = PositivePopupColor;
        else if (delta < 0)
            tmp.color = NegativePopupColor;
        else
            tmp.color = NeutralPopupColor;

        StartCoroutine(AnimatePopup(rt, tmp));
    }

    private void TriggerFlash(Color baseColor)
    {
        if (flashOverlayImage == null) return;

        if (flashRoutine != null)
            StopCoroutine(flashRoutine);

        flashRoutine = StartCoroutine(FlashRoutine(baseColor));
    }

    private IEnumerator FlashRoutine(Color baseColor)
    {
        Color startColor = new Color(baseColor.r, baseColor.g, baseColor.b, flashMaxAlpha);
        Color endColor = new Color(baseColor.r, baseColor.g, baseColor.b, 0f);

        flashOverlayImage.color = startColor;

        float elapsed = 0f;
        while (elapsed < flashFadeDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / flashFadeDuration);
            flashOverlayImage.color = Color.Lerp(startColor, endColor, t);
            yield return null;
        }

        flashOverlayImage.color = endColor;
        flashRoutine = null;
    }

    private IEnumerator AnimatePopup(RectTransform rt, TextMeshProUGUI tmp)
    {
        Vector2 startPos = rt.anchoredPosition;
        Vector2 endPos = startPos + new Vector2(0f, popupFloatDistance);
        Color startColor = tmp.color;

        float elapsed = 0f;
        while (elapsed < popupDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / popupDuration);

            // Ease-out movement
            float eased = 1f - Mathf.Pow(1f - t, 3f);
            rt.anchoredPosition = Vector2.Lerp(startPos, endPos, eased);

            // Hold briefly, then fade out over second half
            float alpha = t < 0.4f ? 1f : Mathf.Lerp(1f, 0f, (t - 0.4f) / 0.6f);
            tmp.color = new Color(startColor.r, startColor.g, startColor.b, alpha);

            yield return null;
        }

        Destroy(rt.gameObject);
    }
}