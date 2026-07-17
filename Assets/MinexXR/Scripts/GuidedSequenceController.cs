using System;
using System.Collections.Generic;
using UnityEngine;

namespace MinexXR
{
    /// <summary>
    /// Secuencia guiada de capacitación: valida la pieza seleccionada en cada
    /// paso, entrega retroalimentación y registra errores y tiempo.
    /// </summary>
    public class GuidedSequenceController : MonoBehaviour
    {
        public class Step
        {
            public string partId;
            public string instruction;
            public Step(string partId, string instruction)
            {
                this.partId = partId;
                this.instruction = instruction;
            }
        }

        Step[] steps;
        Dictionary<string, PumpPart> partById;
        Func<int, Vector3> trayPosition;

        int index = -1;
        int errors;
        float startTime;
        bool running;

        /// <summary>(índice de paso, total de pasos, paso actual)</summary>
        public event Action<int, int, Step> OnStepChanged;
        /// <summary>(mensaje, fue correcto)</summary>
        public event Action<string, bool> OnFeedback;
        /// <summary>(errores, segundos transcurridos, total de pasos)</summary>
        public event Action<int, float, int> OnCompleted;

        public void Init(Step[] sequenceSteps, IEnumerable<PumpPart> parts, Func<int, Vector3> trayPositionForStep)
        {
            if (sequenceSteps == null) throw new ArgumentNullException(nameof(sequenceSteps));
            if (parts == null) throw new ArgumentNullException(nameof(parts));
            if (trayPositionForStep == null) throw new ArgumentNullException(nameof(trayPositionForStep));

            steps = sequenceSteps;
            trayPosition = trayPositionForStep;
            partById = new Dictionary<string, PumpPart>();
            foreach (var p in parts)
            {
                if (p == null || string.IsNullOrEmpty(p.partId))
                {
                    Debug.LogWarning("[MINEX XR] Pieza sin identificador válido; se omite del índice de la secuencia guiada.");
                    continue;
                }
                if (partById.ContainsKey(p.partId))
                {
                    Debug.LogWarning($"[MINEX XR] Identificador de pieza duplicado '{p.partId}'; se conserva la primera y se ignoran las demás.");
                    continue;
                }
                partById[p.partId] = p;
            }

            for (int i = 0; i < steps.Length; i++)
            {
                var step = steps[i];
                if (step == null || string.IsNullOrEmpty(step.partId) || !partById.ContainsKey(step.partId))
                    Debug.LogError($"[MINEX XR] El paso {i + 1} de la secuencia guiada referencia una pieza inexistente ('{step?.partId}'). Revisa la configuración de la secuencia.");
            }
        }

        public void Begin()
        {
            if (steps == null || steps.Length == 0)
            {
                Debug.LogError("[MINEX XR] No se puede iniciar la secuencia guiada: no hay pasos configurados. Verifica que Init() se llamó con pasos válidos.");
                return;
            }
            errors = 0;
            startTime = Time.time;
            running = true;
            SetStep(0);
        }

        public void StopSequence()
        {
            if (running && index >= 0 && index < steps.Length
                && TryGetPart(steps[index].partId, out var current))
                current.SetTargetHighlight(false);
            running = false;
            index = -1;
        }

        public void HandlePartClicked(PumpPart part)
        {
            if (!running || index < 0) return;

            var step = steps[index];
            if (part.partId == step.partId)
            {
                part.SetTargetHighlight(false);
                OnFeedback?.Invoke($"Correcto: {part.displayName} retirada.", true);

                bool last = index >= steps.Length - 1;
                int stepIdx = index;
                if (last) running = false;

                part.RemoveToTray(trayPosition(stepIdx), () =>
                {
                    if (last)
                        OnCompleted?.Invoke(errors, Time.time - startTime, steps.Length);
                });

                if (!last) SetStep(index + 1);
            }
            else
            {
                errors++;
                OnFeedback?.Invoke("Esa pieza no corresponde a este paso. Observa la pieza destacada e inténtalo nuevamente.", false);
            }
        }

        void SetStep(int i)
        {
            index = i;
            var step = steps[i];
            if (TryGetPart(step.partId, out var part))
                part.SetTargetHighlight(true);
            OnStepChanged?.Invoke(i, steps.Length, step);
        }

        bool TryGetPart(string partId, out PumpPart part)
        {
            if (partById != null && !string.IsNullOrEmpty(partId) && partById.TryGetValue(partId, out part))
                return true;
            part = null;
            Debug.LogError($"[MINEX XR] No se encontró la pieza con identificador '{partId}' requerida por la secuencia guiada. Revisa la configuración de la secuencia.");
            return false;
        }
    }
}
