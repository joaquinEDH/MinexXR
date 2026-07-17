using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace MinexXR
{
    /// <summary>
    /// Construye toda la interfaz (uGUI) por código: menú principal,
    /// instrucciones, HUD de actividad, panel de información de pieza,
    /// retroalimentación y resumen final.
    /// </summary>
    public class TrainingUI : MonoBehaviour
    {
        public event Action OnGuidedSelected;
        public event Action OnFreeSelected;
        public event Action OnQuit;
        public event Action OnBegin;
        public event Action OnToggleExploded;
        public event Action OnRestart;
        public event Action OnMenu;
        public event Action OnCloseInfo;

        static readonly Color PanelBg     = new Color(0.045f, 0.075f, 0.115f, 0.94f);
        static readonly Color CardBg      = new Color(0.08f, 0.115f, 0.16f, 0.97f);
        static readonly Color BarBg       = new Color(0.05f, 0.08f, 0.12f, 0.88f);
        static readonly Color Accent      = new Color(1f, 0.71f, 0.33f);
        static readonly Color ButtonBg    = new Color(0.15f, 0.22f, 0.3f, 1f);
        static readonly Color ButtonAlt   = new Color(0.11f, 0.15f, 0.2f, 1f);
        static readonly Color TextMain    = new Color(0.93f, 0.95f, 0.97f);
        static readonly Color TextDim     = new Color(0.62f, 0.68f, 0.74f);
        static readonly Color OkColor     = new Color(0.13f, 0.55f, 0.28f, 0.95f);
        static readonly Color ErrorColor  = new Color(0.66f, 0.16f, 0.16f, 0.95f);

        Font font;
        GameObject menuScreen, instructionsScreen, hud, summaryScreen, infoPanel;
        Text instrTitle, instrBody, stepLabel, stepInstruction;
        Text infoName, infoFunc, infoDesc, summaryBody, explodeLabel, feedbackLabel;
        Image feedbackBg;
        CanvasGroup feedbackGroup;
        Coroutine feedbackCo;

        public void Build()
        {
            font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (font == null)
                Debug.LogError("[MINEX XR] No se pudo cargar la fuente integrada 'LegacyRuntime.ttf'; los textos de la interfaz podrían no mostrarse.");

            var canvasGo = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasGo.transform.SetParent(transform, false);
            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;

            var root = canvasGo.transform;
            BuildMenu(root);
            BuildInstructions(root);
            BuildHud(root);
            BuildInfoPanel(root);
            BuildSummary(root);
            BuildWatermark(root);

            ShowMenu();
        }

        // ---------- pantallas ----------

        public void ShowMenu()
        {
            HideAll();
            menuScreen.SetActive(true);
        }

        public void ShowInstructions(string title, string body)
        {
            HideAll();
            instrTitle.text = title;
            instrBody.text = body;
            instructionsScreen.SetActive(true);
        }

        public void ShowHud(bool guided)
        {
            HideAll();
            hud.SetActive(true);
            if (!guided)
            {
                stepLabel.text = "Exploración libre";
                stepInstruction.text = "Haz clic en una pieza para consultar su información. Arrastra para rotar la cámara, usa la rueda para acercar y la tecla E para alternar la vista explosionada.";
            }
        }

        public void SetStep(int index, int total, string instruction)
        {
            stepLabel.text = $"Paso {index + 1} de {total}";
            stepInstruction.text = instruction;
        }

        public void ShowSummary(int errors, float seconds, int totalSteps)
        {
            HideAll();
            int min = Mathf.FloorToInt(seconds / 60f);
            int sec = Mathf.FloorToInt(seconds % 60f);
            summaryBody.text =
                $"Pasos completados: {totalSteps} de {totalSteps}\n" +
                $"Errores cometidos: {errors}\n" +
                $"Tiempo total: {min:00}:{sec:00}";
            summaryScreen.SetActive(true);
        }

        public void ShowPartInfo(PumpPart part)
        {
            infoName.text = part.displayName;
            infoFunc.text = part.function;
            infoDesc.text = part.description;
            infoPanel.SetActive(true);
        }

        public void HidePartInfo()
        {
            infoPanel.SetActive(false);
        }

        public void SetExplodedLabel(bool exploded)
        {
            explodeLabel.text = exploded ? "Vista ensamblada (E)" : "Vista explosionada (E)";
        }

        public void ShowFeedback(string message, bool ok)
        {
            feedbackLabel.text = message;
            feedbackBg.color = ok ? OkColor : ErrorColor;
            if (feedbackCo != null) StopCoroutine(feedbackCo);
            feedbackCo = StartCoroutine(FeedbackRoutine());
        }

        void HideAll()
        {
            menuScreen.SetActive(false);
            instructionsScreen.SetActive(false);
            hud.SetActive(false);
            summaryScreen.SetActive(false);
            infoPanel.SetActive(false);
        }

        IEnumerator FeedbackRoutine()
        {
            feedbackGroup.gameObject.SetActive(true);
            feedbackGroup.alpha = 1f;
            yield return new WaitForSeconds(2.2f);
            float t = 0f;
            while (t < 0.5f)
            {
                t += Time.deltaTime;
                feedbackGroup.alpha = 1f - t / 0.5f;
                yield return null;
            }
            feedbackGroup.gameObject.SetActive(false);
        }

        // ---------- construcción ----------

        void BuildMenu(Transform root)
        {
            var bg = Panel(root, "MenuScreen", PanelBg);
            Stretch(bg.rectTransform);
            menuScreen = bg.gameObject;

            var col = NewRect("Column", bg.transform);
            col.sizeDelta = new Vector2(820, 860);
            var v = col.gameObject.AddComponent<VerticalLayoutGroup>();
            ConfigureLayout(v, TextAnchor.MiddleCenter, 18);

            MakeText(col, "Kicker", "PROYECTO MINEX XR", 20, Accent, TextAnchor.MiddleCenter, true, 780, 30);
            MakeText(col, "Title", "Módulo de Capacitación VR", 56, TextMain, TextAnchor.MiddleCenter, true, 780, 130);
            MakeText(col, "Subtitle",
                "Equipo de referencia: bomba hidráulica de pistones\nParker Denison Gold Cup P14 (por confirmar con el cliente)",
                22, TextDim, TextAnchor.MiddleCenter, false, 780, 80);
            MakeText(col, "Spacer", " ", 18, TextDim, TextAnchor.MiddleCenter, false, 780, 20);
            MakeButton(col, "Capacitación guiada", ButtonBg, () => OnGuidedSelected?.Invoke(), 380, 62, 24);
            MakeButton(col, "Exploración libre", ButtonBg, () => OnFreeSelected?.Invoke(), 380, 62, 24);
            MakeButton(col, "Salir", ButtonAlt, () => OnQuit?.Invoke(), 380, 52, 20);
            MakeText(col, "Footer",
                "Boceto funcional v0.1 · Julio 2026\nMaqueta preliminar para validación de alcance — no representa el producto final",
                15, TextDim, TextAnchor.MiddleCenter, false, 780, 70);
        }

        void BuildInstructions(Transform root)
        {
            var dim = Panel(root, "InstructionsScreen", new Color(0f, 0f, 0f, 0.72f));
            Stretch(dim.rectTransform);
            instructionsScreen = dim.gameObject;

            var card = Panel(dim.transform, "Card", CardBg);
            card.rectTransform.sizeDelta = new Vector2(880, 620);
            var v = card.gameObject.AddComponent<VerticalLayoutGroup>();
            ConfigureLayout(v, TextAnchor.UpperCenter, 16, 32);

            instrTitle = MakeText(card.transform, "Title", "", 32, Accent, TextAnchor.MiddleCenter, true, 800, 50);
            instrBody = MakeText(card.transform, "Body", "", 21, TextMain, TextAnchor.UpperLeft, false, 800, 390);
            MakeButton(card.transform, "Comenzar", ButtonBg, () => OnBegin?.Invoke(), 300, 60, 24);
        }

        void BuildHud(Transform root)
        {
            hud = NewRect("HUD", root).gameObject;
            Stretch((RectTransform)hud.transform);
            var hudImg = hud.AddComponent<CanvasGroup>(); // contenedor sin gráfico propio
            hudImg.blocksRaycasts = true;

            // barra superior
            var top = Panel(hud.transform, "TopBar", BarBg);
            var trt = top.rectTransform;
            trt.anchorMin = new Vector2(0, 1);
            trt.anchorMax = new Vector2(1, 1);
            trt.pivot = new Vector2(0.5f, 1);
            trt.offsetMin = new Vector2(0, -96);
            trt.offsetMax = new Vector2(0, 0);

            stepLabel = MakeText(top.transform, "StepLabel", "", 26, Accent, TextAnchor.MiddleLeft, true);
            var slrt = stepLabel.rectTransform;
            slrt.anchorMin = new Vector2(0, 0);
            slrt.anchorMax = new Vector2(0, 1);
            slrt.offsetMin = new Vector2(28, 8);
            slrt.offsetMax = new Vector2(320, -8);

            stepInstruction = MakeText(top.transform, "StepInstruction", "", 20, TextMain, TextAnchor.MiddleLeft);
            var sirt = stepInstruction.rectTransform;
            sirt.anchorMin = new Vector2(0, 0);
            sirt.anchorMax = new Vector2(1, 1);
            sirt.offsetMin = new Vector2(340, 8);
            sirt.offsetMax = new Vector2(-28, -8);

            // banner de retroalimentación
            feedbackBg = Panel(hud.transform, "Feedback", OkColor);
            var frt = feedbackBg.rectTransform;
            frt.anchorMin = frt.anchorMax = new Vector2(0.5f, 1);
            frt.pivot = new Vector2(0.5f, 1);
            frt.sizeDelta = new Vector2(860, 58);
            frt.anchoredPosition = new Vector2(0, -112);
            feedbackBg.raycastTarget = false;
            feedbackGroup = feedbackBg.gameObject.AddComponent<CanvasGroup>();
            feedbackGroup.blocksRaycasts = false;
            feedbackLabel = MakeText(feedbackBg.transform, "Label", "", 20, Color.white, TextAnchor.MiddleCenter, true);
            Stretch(feedbackLabel.rectTransform);
            feedbackGroup.gameObject.SetActive(false);

            // botones inferiores
            var bottom = NewRect("BottomBar", hud.transform);
            bottom.anchorMin = bottom.anchorMax = new Vector2(0, 0);
            bottom.pivot = new Vector2(0, 0);
            bottom.anchoredPosition = new Vector2(24, 24);
            bottom.sizeDelta = new Vector2(900, 56);
            var h = bottom.gameObject.AddComponent<HorizontalLayoutGroup>();
            ConfigureLayout(h, TextAnchor.MiddleLeft, 12);

            var explodeBtn = MakeButton(bottom, "Vista explosionada (E)", ButtonBg, () => OnToggleExploded?.Invoke(), 280, 52, 19);
            explodeLabel = explodeBtn.GetComponentInChildren<Text>();
            MakeButton(bottom, "Reiniciar", ButtonAlt, () => OnRestart?.Invoke(), 160, 52, 19);
            MakeButton(bottom, "Menú principal", ButtonAlt, () => OnMenu?.Invoke(), 200, 52, 19);
        }

        void BuildInfoPanel(Transform root)
        {
            var card = Panel(root, "InfoPanel", CardBg);
            infoPanel = card.gameObject;
            var rt = card.rectTransform;
            rt.anchorMin = rt.anchorMax = new Vector2(1, 0.5f);
            rt.pivot = new Vector2(1, 0.5f);
            rt.anchoredPosition = new Vector2(-24, 0);
            rt.sizeDelta = new Vector2(420, 600);
            var v = card.gameObject.AddComponent<VerticalLayoutGroup>();
            ConfigureLayout(v, TextAnchor.UpperLeft, 10, 24);

            infoName = MakeText(card.transform, "Name", "", 26, Accent, TextAnchor.MiddleLeft, true, 372, 64);
            MakeText(card.transform, "FuncHeader", "FUNCIÓN", 15, TextDim, TextAnchor.MiddleLeft, true, 372, 24);
            infoFunc = MakeText(card.transform, "Func", "", 18, TextMain, TextAnchor.UpperLeft, false, 372, 120);
            MakeText(card.transform, "DescHeader", "DESCRIPCIÓN", 15, TextDim, TextAnchor.MiddleLeft, true, 372, 24);
            infoDesc = MakeText(card.transform, "Desc", "", 18, TextMain, TextAnchor.UpperLeft, false, 372, 190);
            MakeText(card.transform, "Disclaimer",
                "Contenido preliminar de demostración.\nSujeto a validación por experto técnico.",
                14, TextDim, TextAnchor.MiddleLeft, false, 372, 50);
            MakeButton(card.transform, "Cerrar", ButtonAlt, () => OnCloseInfo?.Invoke(), 150, 44, 18);
        }

        void BuildSummary(Transform root)
        {
            var dim = Panel(root, "SummaryScreen", new Color(0f, 0f, 0f, 0.72f));
            Stretch(dim.rectTransform);
            summaryScreen = dim.gameObject;

            var card = Panel(dim.transform, "Card", CardBg);
            card.rectTransform.sizeDelta = new Vector2(720, 520);
            var v = card.gameObject.AddComponent<VerticalLayoutGroup>();
            ConfigureLayout(v, TextAnchor.MiddleCenter, 18, 32);

            MakeText(card.transform, "Title", "Actividad completada", 36, new Color(0.35f, 0.85f, 0.5f), TextAnchor.MiddleCenter, true, 640, 60);
            MakeText(card.transform, "Sub", "Resumen de la secuencia guiada de desmontaje", 20, TextDim, TextAnchor.MiddleCenter, false, 640, 34);
            summaryBody = MakeText(card.transform, "Stats", "", 24, TextMain, TextAnchor.MiddleCenter, false, 640, 140);
            MakeButton(card.transform, "Reiniciar actividad", ButtonBg, () => OnRestart?.Invoke(), 320, 58, 22);
            MakeButton(card.transform, "Volver al menú", ButtonAlt, () => OnMenu?.Invoke(), 320, 52, 20);
        }

        void BuildWatermark(Transform root)
        {
            var wm = MakeText(root, "Watermark",
                "MAQUETA PRELIMINAR — CONTENIDO NO VALIDADO · MINEX XR", 14,
                new Color(0.7f, 0.74f, 0.78f, 0.55f), TextAnchor.MiddleRight);
            var rt = wm.rectTransform;
            rt.anchorMin = rt.anchorMax = new Vector2(1, 0);
            rt.pivot = new Vector2(1, 0);
            rt.anchoredPosition = new Vector2(-16, 8);
            rt.sizeDelta = new Vector2(760, 24);
        }

        // ---------- helpers ----------

        static void ConfigureLayout(HorizontalOrVerticalLayoutGroup layout, TextAnchor alignment, float spacing, int padding = 0)
        {
            layout.childAlignment = alignment;
            layout.spacing = spacing;
            layout.childControlWidth = false;
            layout.childControlHeight = false;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = false;
            layout.padding = new RectOffset(padding, padding, padding, padding);
        }

        static RectTransform NewRect(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return (RectTransform)go.transform;
        }

        static Image Panel(Transform parent, string name, Color color)
        {
            var rt = NewRect(name, parent);
            var img = rt.gameObject.AddComponent<Image>();
            img.color = color;
            return img;
        }

        static void Stretch(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        Text MakeText(Transform parent, string name, string content, int size, Color color, TextAnchor anchor, bool bold = false, float width = 0, float height = 0)
        {
            var rt = NewRect(name, parent);
            if (width > 0) rt.sizeDelta = new Vector2(width, height);
            var t = rt.gameObject.AddComponent<Text>();
            t.font = font;
            t.fontSize = size;
            t.color = color;
            t.alignment = anchor;
            t.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.raycastTarget = false;
            t.text = content;
            return t;
        }

        Button MakeButton(Transform parent, string label, Color bg, Action onClick, float width, float height, int fontSize)
        {
            var img = Panel(parent, "Btn_" + label, bg);
            img.rectTransform.sizeDelta = new Vector2(width, height);
            var btn = img.gameObject.AddComponent<Button>();
            btn.targetGraphic = img;
            var t = MakeText(img.transform, "Label", label, fontSize, TextMain, TextAnchor.MiddleCenter);
            Stretch(t.rectTransform);
            btn.onClick.AddListener(() => onClick?.Invoke());
            return btn;
        }
    }
}
