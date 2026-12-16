#if UNITY_EDITOR
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

public class TriviaUIStyler : EditorWindow
{
    private TMP_FontAsset bodyFont;
    private TMP_FontAsset displayFont;
    private Sprite customBackgroundSprite;
    private bool stylePanels = true;
    private bool addButtonShadows = true;

    [MenuItem("Tools/Trivia/UI & Font Styler")]
    public static void OpenWindow()
    {
        GetWindow<TriviaUIStyler>("Trivia UI Styler");
    }

    private void OnGUI()
    {
        GUILayout.Label("1. Bulk Font Swapper", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox(
            "Assign at least a Body Font. If Display Font is set, it will automatically apply to headers, scores, timers, and buttons across both TextMeshProUGUI and TextMeshPro.",
            MessageType.None);

        bodyFont = (TMP_FontAsset)EditorGUILayout.ObjectField("Body / Question Font", bodyFont, typeof(TMP_FontAsset), false);
        displayFont = (TMP_FontAsset)EditorGUILayout.ObjectField("Display / Header Font (Optional)", displayFont, typeof(TMP_FontAsset), false);

        EditorGUILayout.Space(6);
        GUI.enabled = bodyFont != null || displayFont != null;
        if (GUILayout.Button("Swap All Scene Fonts", GUILayout.Height(30)))
        {
            BulkSwapFonts();
        }
        GUI.enabled = true;

        EditorGUILayout.Space(16);
        GUILayout.Label("2. Button, Panel & Background Theme Styler", EditorStyles.boldLabel);
        customBackgroundSprite = (Sprite)EditorGUILayout.ObjectField(
            "Custom Background Sprite (Optional)",
            customBackgroundSprite,
            typeof(Sprite),
            false);

        stylePanels = EditorGUILayout.Toggle("Style Header, Answer Box & BG", stylePanels);
        addButtonShadows = EditorGUILayout.Toggle("Add Drop Shadows to Buttons", addButtonShadows);

        EditorGUILayout.Space(6);
        if (GUILayout.Button("Apply Colors & Styles to UI", GUILayout.Height(34)))
        {
            ApplyThemeStyles();
        }
    }

    private void BulkSwapFonts()
    {
        TMP_Text[] allTexts = FindObjectsByType<TMP_Text>(FindObjectsInactive.Include);
        if (allTexts.Length == 0)
        {
            Debug.LogWarning("No TextMeshPro components found in the current scene.");
            return;
        }

        Undo.RecordObjects(allTexts, "Bulk Swap TMP Fonts");

        TMP_FontAsset fallbackBody = bodyFont != null ? bodyFont : displayFont;
        TMP_FontAsset fallbackDisplay = displayFont != null ? displayFont : bodyFont;

        int updated = 0;
        foreach (TMP_Text tmp in allTexts)
        {
            bool isDisplayElement = IsDisplayText(tmp);
            tmp.font = isDisplayElement ? fallbackDisplay : fallbackBody;
            EditorUtility.SetDirty(tmp);
            updated++;
        }

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        Debug.Log($"Swapped fonts on {updated} TextMeshPro components (UI & 3D).");
    }

    private void ApplyThemeStyles()
    {
        Color backgroundFallbackColor = Hex("#0B1220");
        Color headerBg = Hex("#1E293B");
        Color answerBoxBg = Hex("#0F2922");
        Color transparent = new Color(0f, 0f, 0f, 0f);
        Color textPrimary = Hex("#F8FAFC");
        Color textMuted = Hex("#CBD5E1");

        if (stylePanels)
        {
            Image[] allImages = FindObjectsByType<Image>(FindObjectsInactive.Include);
            Undo.RecordObjects(allImages, "Style UI Panels & Background");

            foreach (Image img in allImages)
            {
                if (img.GetComponent<Button>() != null || img.GetComponent<TMP_InputField>() != null)
                    continue;

                string lowerName = img.gameObject.name.ToLowerInvariant().Replace(" ", "");

                if (lowerName.Contains("background") || lowerName.Equals("bg"))
                {
                    img.raycastTarget = false;
                    if (customBackgroundSprite != null)
                    {
                        img.sprite = customBackgroundSprite;
                        img.color = Color.white;
                    }
                    else
                    {
                        img.sprite = null;
                        img.color = backgroundFallbackColor;
                    }
                    EditorUtility.SetDirty(img);
                    continue;
                }

                if (lowerName.Contains("scoreoverride"))
                {
                    img.color = transparent;
                    img.raycastTarget = false;
                }
                else if (lowerName.Contains("header"))
                {
                    img.color = headerBg;
                    img.raycastTarget = false;
                }
                else if (lowerName.Contains("answerbox"))
                {
                    img.color = answerBoxBg;
                    img.raycastTarget = false;
                }
                else if (lowerName.Contains("panel"))
                {
                    img.color = transparent;
                    img.raycastTarget = false;
                }

                EditorUtility.SetDirty(img);
            }

            TMP_InputField[] inputs = FindObjectsByType<TMP_InputField>(FindObjectsInactive.Include);
            foreach (TMP_InputField input in inputs)
            {
                Undo.RecordObject(input, "Style Input Field");
                if (input.targetGraphic != null)
                    input.targetGraphic.color = Hex("#1E293B");
                if (input.textComponent != null)
                    input.textComponent.color = textPrimary;
                if (input.placeholder is TMP_Text ph)
                    ph.color = textMuted;
                EditorUtility.SetDirty(input);
            }
        }

        TMP_Text[] allTexts = FindObjectsByType<TMP_Text>(FindObjectsInactive.Include);
        Undo.RecordObjects(allTexts, "Style TMP Text Elements");

        foreach (TMP_Text tmp in allTexts)
        {
            if (tmp.GetComponentInParent<Button>() != null || tmp.GetComponentInParent<TMP_InputField>() != null)
                continue;

            bool isMuted = MatchesKeyword(tmp.gameObject.name, "placeholder", "hint", "subtitle");
            tmp.color = isMuted ? textMuted : textPrimary;

            if (IsDisplayText(tmp))
                tmp.fontStyle |= FontStyles.Bold;

            EditorUtility.SetDirty(tmp);
        }

        Button[] allButtons = FindObjectsByType<Button>(FindObjectsInactive.Include);
        Undo.RecordObjects(allButtons, "Style Trivia Buttons");

        foreach (Button btn in allButtons)
        {
            TMP_Text label = btn.GetComponentInChildren<TMP_Text>(true);
            string identifier = (btn.gameObject.name + " " + (label != null ? label.text : "")).ToLowerInvariant();

            if (btn.targetGraphic != null)
            {
                Undo.RecordObject(btn.targetGraphic, "Reset Button Graphic Tint");
                btn.targetGraphic.color = Color.white;
                EditorUtility.SetDirty(btn.targetGraphic);
            }

            btn.transition = Selectable.Transition.ColorTint;
            btn.colors = BuildButtonColorBlock(identifier);

            if (label != null)
            {
                Undo.RecordObject(label, "Style Button Label");
                label.color = textPrimary;
                label.fontStyle |= FontStyles.Bold;
                EditorUtility.SetDirty(label);
            }

            if (addButtonShadows)
            {
                Shadow shadow = btn.GetComponent<Shadow>();
                if (shadow == null)
                    shadow = Undo.AddComponent<Shadow>(btn.gameObject);

                shadow.effectColor = new Color(0f, 0f, 0f, 0.5f);
                shadow.effectDistance = new Vector2(0f, -4f);
            }

            EditorUtility.SetDirty(btn);
        }

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        Debug.Log($"Styled {allTexts.Length} text components and {allButtons.Length} buttons.");
    }

    private static ColorBlock BuildButtonColorBlock(string id)
    {
        ColorBlock cb = ColorBlock.defaultColorBlock;
        cb.colorMultiplier = 1f;
        cb.fadeDuration = 0.08f;

        if (id.Contains("incorrect") || id.Contains("wrong"))
        {
            Color normal = Hex("#DC2626");
            cb.normalColor = normal;
            cb.highlightedColor = new Color(0.95f, 0.35f, 0.35f, 1f);
            cb.pressedColor = new Color(0.55f, 0.06f, 0.06f, 1f);
            cb.selectedColor = normal;
            cb.disabledColor = new Color(normal.r, normal.g, normal.b, 0.5f);
            return cb;
        }

        Color baseColor = GetButtonBaseColor(id);
        cb.normalColor = baseColor;
        cb.highlightedColor = Color.Lerp(baseColor, Color.white, 0.20f);
        cb.pressedColor = Color.Lerp(baseColor, Color.black, 0.28f);
        cb.selectedColor = baseColor;
        cb.disabledColor = new Color(baseColor.r, baseColor.g, baseColor.b, 0.35f);
        return cb;
    }

    private static bool IsDisplayText(TMP_Text tmp)
    {
        return tmp.GetComponentInParent<Button>() != null ||
               tmp.fontSize >= 36f ||
               MatchesKeyword(tmp.gameObject.name, "timer", "score", "round", "turn", "title", "header", "result");
    }

    private static Color GetButtonBaseColor(string id)
    {
        if (id.Contains("easy"))                                       return Hex("#1E8E5A");
        if (id.Contains("medium"))                                     return Hex("#D97706");
        if (id.Contains("hard"))                                       return Hex("#C83232");
        if (id.Contains("incorrect") || id.Contains("wrong"))          return Hex("#DC2626");
        if (id.Contains("correct") || id.Contains("right"))            return Hex("#16A34A");
        if (id.Contains("end timer") || id.Contains("end early"))      return Hex("#9333EA");
        if (id.Contains("start") || id.Contains("play") || id.Contains("again"))
                                                                       return Hex("#F76900");
        return Hex("#334155");
    }

    private static bool MatchesKeyword(string source, params string[] keywords)
    {
        string lower = source.ToLowerInvariant();
        foreach (string kw in keywords)
        {
            if (lower.Contains(kw)) return true;
        }
        return false;
    }

    private static Color Hex(string hex)
    {
        ColorUtility.TryParseHtmlString(hex, out Color col);
        return col;
    }
}
#endif