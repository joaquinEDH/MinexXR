using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;

namespace MinexXR
{
    /// <summary>
    /// Punto de entrada del boceto funcional MINEX XR. Construye toda la
    /// escena en tiempo de ejecución (cámara, luces, bomba, UI) y coordina
    /// los modos: menú, capacitación guiada, exploración libre y resumen.
    /// Solo requiere existir en un GameObject de una escena vacía.
    /// </summary>
    public class AppBootstrap : MonoBehaviour
    {
        enum AppState { Menu, Instructions, Free, Guided, Summary }

        AppState state;
        AppState pendingMode;
        AppState lastMode = AppState.Guided;

        Camera cam;
        OrbitCameraController orbit;
        ExplodedViewController exploded;
        GuidedSequenceController sequence;
        PartInteractionController interaction;
        TrainingUI ui;
        AudioFeedback audioFx;
        List<PumpPart> parts;
        PumpPart selectedPart;

        static readonly Vector3 TrayBase = new Vector3(2.2f, -0.55f, -1.1f);

        void Awake()
        {
            EnsureCamera();
            EnsureLights();
            EnsureEventSystem();
            BuildGround();
            BuildPump();
            BuildControllers();
            BuildUi();
        }

        void Start()
        {
            GoToMenu();
        }

        void Update()
        {
            if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame
                && (state == AppState.Free || state == AppState.Guided))
            {
                exploded.Toggle();
            }
        }

        // ---------- construcción de la escena ----------

        void EnsureCamera()
        {
            cam = Camera.main;
            if (cam == null)
            {
                var go = new GameObject("Main Camera");
                go.tag = "MainCamera";
                cam = go.AddComponent<Camera>();
                go.AddComponent<AudioListener>();
            }
            cam.fieldOfView = 55f;
            orbit = cam.GetComponent<OrbitCameraController>();
            if (orbit == null) orbit = cam.gameObject.AddComponent<OrbitCameraController>();
        }

        void EnsureLights()
        {
            if (FindFirstObjectByType<Light>() != null) return;

            var key = new GameObject("Directional Light").AddComponent<Light>();
            key.type = LightType.Directional;
            key.intensity = 1.15f;
            key.color = new Color(1f, 0.96f, 0.9f);
            key.shadows = LightShadows.Soft;
            key.transform.rotation = Quaternion.Euler(45f, -35f, 0f);

            var fill = new GameObject("Fill Light").AddComponent<Light>();
            fill.type = LightType.Directional;
            fill.intensity = 0.35f;
            fill.color = new Color(0.75f, 0.82f, 0.95f);
            fill.shadows = LightShadows.None;
            fill.transform.rotation = Quaternion.Euler(340f, 140f, 0f);
        }

        void EnsureEventSystem()
        {
            if (FindFirstObjectByType<EventSystem>() != null) return;
            var es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            es.AddComponent<InputSystemUIInputModule>();
        }

        void BuildGround()
        {
            var ground = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            ground.name = "Plataforma";
            ground.transform.position = new Vector3(0f, -0.87f, 0f);
            ground.transform.localScale = new Vector3(9f, 0.02f, 9f);
            ground.GetComponent<Renderer>().material.color = new Color(0.14f, 0.15f, 0.18f);
            ground.layer = 2; // Ignore Raycast: no interfiere con la selección de piezas
        }

        void BuildPump()
        {
            var pumpRoot = new GameObject("Bomba_GoldCup_P14");
            pumpRoot.transform.position = Vector3.zero;
            parts = PumpModelBuilder.Build(pumpRoot.transform);
        }

        void BuildControllers()
        {
            exploded = gameObject.AddComponent<ExplodedViewController>();
            exploded.Init(parts);

            sequence = gameObject.AddComponent<GuidedSequenceController>();
            sequence.Init(BuildSteps(), parts, i => TrayBase + new Vector3(0f, 0f, i * 0.8f));

            interaction = gameObject.AddComponent<PartInteractionController>();
            interaction.Init(cam, orbit);

            audioFx = gameObject.AddComponent<AudioFeedback>();

            interaction.OnPartClicked = HandlePartClicked;
            sequence.OnStepChanged += (i, total, step) => ui.SetStep(i, total, step.instruction);
            sequence.OnFeedback += (msg, ok) =>
            {
                ui.ShowFeedback(msg, ok);
                if (ok) audioFx.PlayCorrect(); else audioFx.PlayWrong();
            };
            sequence.OnCompleted += (errors, seconds, total) =>
            {
                state = AppState.Summary;
                interaction.interactionEnabled = false;
                audioFx.PlayComplete();
                ui.ShowSummary(errors, seconds, total);
            };
        }

        static GuidedSequenceController.Step[] BuildSteps()
        {
            return new[]
            {
                new GuidedSequenceController.Step("tapa",
                    "Retira la tapa trasera (cubierta de puertos) para acceder al interior de la bomba."),
                new GuidedSequenceController.Step("placa",
                    "Retira la placa de válvulas que distribuye el fluido entre aspiración e impulsión."),
                new GuidedSequenceController.Step("barrilete",
                    "Extrae el barrilete portapistones, el conjunto rotatorio que bombea el fluido."),
                new GuidedSequenceController.Step("eje",
                    "Extrae el eje de transmisión que acopla la bomba al motor.")
            };
        }

        void BuildUi()
        {
            var uiGo = new GameObject("UI");
            ui = uiGo.AddComponent<TrainingUI>();
            ui.Build();

            ui.OnGuidedSelected += () => ShowModeInstructions(AppState.Guided);
            ui.OnFreeSelected += () => ShowModeInstructions(AppState.Free);
            ui.OnBegin += () => StartMode(pendingMode);
            ui.OnToggleExploded += () => exploded.Toggle();
            ui.OnRestart += () => StartMode(state == AppState.Menu ? lastMode : (state == AppState.Free ? AppState.Free : lastMode));
            ui.OnMenu += GoToMenu;
            ui.OnQuit += Quit;
            ui.OnCloseInfo += ClearSelection;

            exploded.OnChanged += b => ui.SetExplodedLabel(b);
        }

        // ---------- flujo de la aplicación ----------

        void ShowModeInstructions(AppState mode)
        {
            pendingMode = mode;
            state = AppState.Instructions;
            if (mode == AppState.Guided)
            {
                ui.ShowInstructions("Capacitación guiada",
                    "Objetivo de la actividad:\n" +
                    "Completar la secuencia básica de desmontaje para inspección de la bomba, seleccionando en cada paso la pieza correcta.\n\n" +
                    "Controles:\n" +
                    "- Arrastrar con el mouse: rotar la cámara\n" +
                    "- Rueda del mouse: acercar o alejar\n" +
                    "- Clic izquierdo: seleccionar una pieza\n" +
                    "- Tecla E: alternar vista explosionada / ensamblada\n\n" +
                    "El sistema destacará con un pulso de color la pieza que corresponde a cada paso. Si seleccionas una pieza incorrecta recibirás retroalimentación y podrás intentarlo de nuevo. Al finalizar verás un resumen con tus resultados.");
            }
            else
            {
                ui.ShowInstructions("Exploración libre",
                    "Objetivo:\n" +
                    "Reconocer los componentes principales de la bomba hidráulica y consultar su nombre, función y descripción.\n\n" +
                    "Controles:\n" +
                    "- Arrastrar con el mouse: rotar la cámara\n" +
                    "- Rueda del mouse: acercar o alejar\n" +
                    "- Clic izquierdo: seleccionar una pieza para ver su información\n" +
                    "- Tecla E: alternar vista explosionada / ensamblada\n\n" +
                    "Usa la vista explosionada para observar los componentes internos que quedan ocultos en el estado ensamblado.");
            }
        }

        void StartMode(AppState mode)
        {
            ResetWorld();
            state = mode;
            lastMode = mode;
            orbit.autoSpin = false;
            orbit.inputEnabled = true;
            orbit.ResetView();
            interaction.interactionEnabled = true;

            ui.ShowHud(mode == AppState.Guided);
            if (mode == AppState.Guided)
                sequence.Begin();
        }

        void GoToMenu()
        {
            ResetWorld();
            state = AppState.Menu;
            interaction.interactionEnabled = false;
            orbit.inputEnabled = false;
            orbit.autoSpin = true;
            orbit.ResetView();
            ui.ShowMenu();
        }

        void ResetWorld()
        {
            sequence.StopSequence();
            ClearSelection();
            foreach (var p in parts)
                p.ResetPart();
            exploded.ResetInstant();
        }

        void HandlePartClicked(PumpPart part)
        {
            if (state == AppState.Guided)
            {
                sequence.HandlePartClicked(part);
            }
            else if (state == AppState.Free)
            {
                if (selectedPart != null) selectedPart.SetSelected(false);
                selectedPart = part;
                part.SetSelected(true);
                ui.ShowPartInfo(part);
            }
        }

        void ClearSelection()
        {
            if (selectedPart != null) selectedPart.SetSelected(false);
            selectedPart = null;
            if (ui != null) ui.HidePartInfo();
        }

        static void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
