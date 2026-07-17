using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MinexXR
{
    /// <summary>
    /// Anima la transición entre vista ensamblada y vista explosionada.
    /// Las piezas ya retiradas (en bandeja) no se ven afectadas.
    /// </summary>
    public class ExplodedViewController : MonoBehaviour
    {
        List<PumpPart> parts;
        float factor;
        Coroutine anim;

        public bool IsExploded { get; private set; }
        public event Action<bool> OnChanged;

        public void Init(List<PumpPart> pumpParts)
        {
            if (pumpParts == null)
                Debug.LogError("[MINEX XR] ExplodedViewController.Init recibió una lista de piezas nula; la vista explosionada no funcionará.");
            parts = pumpParts;
        }

        public void Toggle() => SetExploded(!IsExploded);

        public void SetExploded(bool value, bool instant = false)
        {
            IsExploded = value;
            if (anim != null) StopCoroutine(anim);
            if (instant || !isActiveAndEnabled)
            {
                factor = value ? 1f : 0f;
                Apply();
            }
            else
            {
                anim = StartCoroutine(Animate(value ? 1f : 0f));
            }
            OnChanged?.Invoke(IsExploded);
        }

        public void ResetInstant() => SetExploded(false, true);

        IEnumerator Animate(float to)
        {
            float from = factor;
            float t = 0f;
            const float dur = 0.9f;
            while (t < dur)
            {
                t += Time.deltaTime;
                factor = Mathf.Lerp(from, to, Mathf.SmoothStep(0f, 1f, t / dur));
                Apply();
                yield return null;
            }
            factor = to;
            Apply();
        }

        void Apply()
        {
            if (parts == null) return;
            foreach (var p in parts)
                p.SetExplodedFactor(factor);
        }
    }
}
