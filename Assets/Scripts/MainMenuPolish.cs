using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MainMenuPolish : MonoBehaviour
{
    [Header("Title Breathing")]
    public RectTransform titleRectTransform;
    public float titleBreathAmplitude = 0.025f;
    public float titleBreathSpeed = 2.0f;

    [Header("Optional Ambient Particles")]
    public ParticleSystem ambientParticles;

    [Header("Button Hover & Click Polish")]
    public bool autoHookCanvasButtons = true;
    public float hoverScale = 1.05f;
    public float pressedScale = 0.96f;
    public float scaleSpeed = 14f;

    private Vector3 baseTitleScale = Vector3.one;

    private void Awake()
    {
        if (titleRectTransform != null)
            baseTitleScale = titleRectTransform.localScale;

        if (autoHookCanvasButtons)
        {
            Button[] buttons = FindObjectsByType<Button>(FindObjectsInactive.Include);
            foreach (Button btn in buttons)
            {
                if (btn.GetComponent<MenuButtonHoverScale>() == null)
                {
                    MenuButtonHoverScale hover = btn.gameObject.AddComponent<MenuButtonHoverScale>();
                    hover.hoverScale = hoverScale;
                    hover.pressedScale = pressedScale;
                    hover.scaleSpeed = scaleSpeed;
                }
            }
        }
    }

    private void OnEnable()
    {
        if (ambientParticles != null && !ambientParticles.isPlaying)
            ambientParticles.Play();
    }

    private void Update()
    {
        if (titleRectTransform != null && titleRectTransform.gameObject.activeInHierarchy)
        {
            float wave = 1f + Mathf.Sin(Time.time * titleBreathSpeed) * titleBreathAmplitude;
            titleRectTransform.localScale = baseTitleScale * wave;
        }
    }
}

public class MenuButtonHoverScale : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    public float hoverScale = 1.05f;
    public float pressedScale = 0.96f;
    public float scaleSpeed = 14f;

    private Vector3 initialScale;
    private bool isHovered;
    private bool isPressed;

    private void Awake()
    {
        initialScale = transform.localScale;
    }

    private void OnEnable()
    {
        isHovered = false;
        isPressed = false;
        transform.localScale = initialScale;
    }

    public void OnPointerEnter(PointerEventData eventData) { isHovered = true; }
    public void OnPointerExit(PointerEventData eventData)  { isHovered = false; isPressed = false; }
    public void OnPointerDown(PointerEventData eventData)  { isPressed = true; }
    public void OnPointerUp(PointerEventData eventData)    { isPressed = false; }

    private void Update()
    {
        float multiplier = 1f;
        if (isPressed) multiplier = pressedScale;
        else if (isHovered) multiplier = hoverScale;

        transform.localScale = Vector3.Lerp(
            transform.localScale,
            initialScale * multiplier,
            Time.unscaledDeltaTime * scaleSpeed
        );
    }
}