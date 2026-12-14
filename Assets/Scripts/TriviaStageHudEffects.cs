using UnityEngine;
using UnityEngine.UI;

public class TriviaStageHudEffects : MonoBehaviour
{
    [Header("Active Team Spotlight")]
    public RectTransform team1HeaderContainer;
    public Graphic team1HeaderHighlight;
    public CanvasGroup team1CanvasGroup;

    public RectTransform team2HeaderContainer;
    public Graphic team2HeaderHighlight;
    public CanvasGroup team2CanvasGroup;

    public float activeScale = 1.04f;
    public float inactiveScale = 0.97f;
    public float transitionSpeed = 12f;

    [Header("Round Indicator Pulse")]
    public RectTransform roundBoxRectTransform;
    public Graphic roundBoxHighlight;
    public float roundPulseScale = 1.08f;
    public float roundPulseReturnSpeed = 12f;

    [Header("Timer Progress Bar (Sharp Aesthetic)")]
    public Image timerFillImage;
    public bool snapFillSmoothly = false;
    public float fillSmoothSpeed = 30f;

    public Color fullTimeColor = new Color(0.13f, 0.77f, 0.62f, 1f);
    public Color midTimeColor = new Color(0.92f, 0.62f, 0.14f, 1f);
    public Color lowTimeColor = new Color(0.88f, 0.28f, 0.28f, 1f);

    private int activeTeam = 1;
    private bool hasActiveTurn = false;
    private float totalDuration = 20f;
    private float targetFillRatio = 1f;

    private Vector3 roundBaseScale = Vector3.one;
    private Color roundBaseHighlightColor;
    private bool hasRoundBaseHighlight;

    private static readonly Color ActiveHighlightColor = new Color(0.97f, 0.41f, 0.00f, 0.32f);
    private static readonly Color InactiveHighlightColor = new Color(0f, 0f, 0f, 0f);
    private static readonly Color RoundPulseHighlightColor = new Color(0.97f, 0.41f, 0.00f, 0.25f);

    private void Awake()
    {
        if (roundBoxRectTransform != null)
            roundBaseScale = roundBoxRectTransform.localScale;

        if (roundBoxHighlight != null)
        {
            roundBaseHighlightColor = roundBoxHighlight.color;
            hasRoundBaseHighlight = true;
        }
    }

    private void Update()
    {
        UpdateTeamSpotlight();
        UpdateRoundPulse();
        UpdateTimerBar();
    }

    public void SetActiveTeam(int teamNumber, bool activeTurn = true)
    {
        activeTeam = teamNumber;
        hasActiveTurn = activeTurn;
    }

    public void ClearActiveTeam()
    {
        hasActiveTurn = false;
    }

    public void NotifyRoundChanged()
    {
        if (roundBoxRectTransform != null)
            roundBoxRectTransform.localScale = roundBaseScale * roundPulseScale;

        if (roundBoxHighlight != null)
            roundBoxHighlight.color = RoundPulseHighlightColor;
    }

    public void StartTimerBar(float duration)
    {
        totalDuration = Mathf.Max(0.1f, duration);
        targetFillRatio = 1f;

        if (timerFillImage != null)
        {
            timerFillImage.fillAmount = 1f;
            timerFillImage.color = fullTimeColor;
        }
    }

    public void UpdateTimerBarProgress(float remainingTime)
    {
        targetFillRatio = Mathf.Clamp01(remainingTime / totalDuration);
    }

    public void StopTimerBar(bool emptyBar = false)
    {
        if (emptyBar)
        {
            targetFillRatio = 0f;
            if (timerFillImage != null && !snapFillSmoothly)
                timerFillImage.fillAmount = 0f;
        }
    }

    private void UpdateRoundPulse()
    {
        if (roundBoxRectTransform != null)
        {
            roundBoxRectTransform.localScale = Vector3.Lerp(
                roundBoxRectTransform.localScale,
                roundBaseScale,
                Time.deltaTime * roundPulseReturnSpeed
            );
        }

        if (roundBoxHighlight != null && hasRoundBaseHighlight)
        {
            roundBoxHighlight.color = Color.Lerp(
                roundBoxHighlight.color,
                roundBaseHighlightColor,
                Time.deltaTime * roundPulseReturnSpeed
            );
        }
    }

    private void UpdateTeamSpotlight()
    {
        bool t1Active = hasActiveTurn && activeTeam == 1;
        bool t2Active = hasActiveTurn && activeTeam == 2;

        ApplyTeamVisual(team1HeaderContainer, team1HeaderHighlight, team1CanvasGroup, t1Active, hasActiveTurn);
        ApplyTeamVisual(team2HeaderContainer, team2HeaderHighlight, team2CanvasGroup, t2Active, hasActiveTurn);
    }

    private void ApplyTeamVisual(RectTransform container, Graphic highlight, CanvasGroup group, bool isActive, bool inMatch)
    {
        float targetScale = !inMatch ? 1f : (isActive ? activeScale : inactiveScale);
        float targetAlpha = !inMatch ? 1f : (isActive ? 1f : 0.72f);

        if (container != null)
        {
            container.localScale = Vector3.Lerp(
                container.localScale,
                Vector3.one * targetScale,
                Time.deltaTime * transitionSpeed
            );
        }

        if (group != null)
        {
            group.alpha = Mathf.Lerp(group.alpha, targetAlpha, Time.deltaTime * transitionSpeed);
        }

        if (highlight != null)
        {
            Color targetColor = isActive ? ActiveHighlightColor : InactiveHighlightColor;
            highlight.color = Color.Lerp(highlight.color, targetColor, Time.deltaTime * transitionSpeed);
        }
    }

    private void UpdateTimerBar()
    {
        if (timerFillImage == null) return;

        if (snapFillSmoothly)
        {
            timerFillImage.fillAmount = Mathf.MoveTowards(
                timerFillImage.fillAmount,
                targetFillRatio,
                Time.deltaTime * fillSmoothSpeed
            );
        }
        else
        {
            timerFillImage.fillAmount = targetFillRatio;
        }

        Color targetColor;
        if (targetFillRatio > 0.5f)
        {
            float t = (targetFillRatio - 0.5f) * 2f;
            targetColor = Color.Lerp(midTimeColor, fullTimeColor, t);
        }
        else
        {
            float t = targetFillRatio * 2f;
            targetColor = Color.Lerp(lowTimeColor, midTimeColor, t);
        }

        timerFillImage.color = Color.Lerp(timerFillImage.color, targetColor, Time.deltaTime * 14f);
    }
}