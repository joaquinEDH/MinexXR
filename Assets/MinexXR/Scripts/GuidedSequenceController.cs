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
            steps = sequenceSteps;
            trayPosition = trayPositionForStep;
            partById = new Dictionary<string, PumpPart>();
            foreach (var p in parts)
                partById[p.partId] = p;
        }

        public void Begin()
        {
            errors = 0;
            startTime = Time.time;
            running = true;
            SetStep(0);
        }

        public void StopSequence()
        {
            if (running && index >= 0 && index < steps.Length)
                partById[steps[index].partId].SetTargetHighlight(false);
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
            partById[step.partId].SetTargetHighlight(true);
            OnStepChanged?.Invoke(i, steps.Length, step);
        }
    }
}
