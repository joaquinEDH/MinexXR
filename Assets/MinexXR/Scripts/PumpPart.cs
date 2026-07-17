using System;
using System.Collections;
using UnityEngine;

namespace MinexXR
{
    /// <summary>
    /// Pieza interactiva de la bomba. Guarda su información técnica,
    /// sus posiciones ensamblada/explosionada y maneja su resaltado visual.
    /// </summary>
    public class PumpPart : MonoBehaviour
    {
        public string partId;
        public string displayName;
        public string function;
        public string description;

        Vector3 assembledLocalPos;
        Vector3 explodedLocalPos;

        public bool IsRemoved { get; private set; }

        Renderer[] renderers;
        Color[] baseColors;
        bool hovered, selected, targetHighlighted, tinted;

        static readonly Color SelectColor = new Color(1f, 0.72f, 0.33f);
        static readonly Color TargetColor = new Color(0.25f, 0.85f, 1f);

        public void Init(string id, string name, string func, string desc, Vector3 explodedPos)
        {
            partId = id;
            displayName = name;
            function = func;
            description = desc;
            assembledLocalPos = transform.localPosition;
            explodedLocalPos = explodedPos;

            renderers = GetComponentsInChildren<Renderer>();
            baseColors = new Color[renderers.Length];
            for (int i = 0; i < renderers.Length; i++)
                baseColors[i] = renderers[i].material.color;
        }

        public void SetHover(bool value) { hovered = value && !IsRemoved; }
        public void SetSelected(bool value) { selected = value && !IsRemoved; }
        public void SetTargetHighlight(bool value) { targetHighlighted = value && !IsRemoved; }

        public void SetExplodedFactor(float f)
        {
            if (!IsRemoved)
                transform.localPosition = Vector3.Lerp(assembledLocalPos, explodedLocalPos, f);
        }

        public void RemoveToTray(Vector3 worldTarget, Action onDone = null)
        {
            IsRemoved = true;
            hovered = selected = targetHighlighted = false;
            RestoreBase();
            StartCoroutine(MoveRoutine(worldTarget, onDone));
        }

        public void ResetPart()
        {
            StopAllCoroutines();
            IsRemoved = false;
            hovered = selected = targetHighlighted = false;
            transform.localPosition = assembledLocalPos;
            RestoreBase();
        }

        IEnumerator MoveRoutine(Vector3 worldTarget, Action onDone)
        {
            Vector3 start = transform.position;
            float t = 0f;
            const float dur = 0.7f;
            while (t < dur)
            {
                t += Time.deltaTime;
                float k = Mathf.SmoothStep(0f, 1f, t / dur);
                Vector3 pos = Vector3.Lerp(start, worldTarget, k);
                pos.y += Mathf.Sin(k * Mathf.PI) * 0.6f;
                transform.position = pos;
                yield return null;
            }
            transform.position = worldTarget;
            onDone?.Invoke();
        }

        void Update()
        {
            bool active = !IsRemoved && (hovered || selected || targetHighlighted);
            if (!active)
            {
                if (tinted) RestoreBase();
                return;
            }

            tinted = true;
            float pulse = (Mathf.Sin(Time.time * 5f) + 1f) * 0.5f;
            for (int i = 0; i < renderers.Length; i++)
            {
                Color c = baseColors[i];
                if (hovered) c = Color.Lerp(c, Color.white, 0.22f);
                if (selected) c = Color.Lerp(c, SelectColor, 0.45f);
                if (targetHighlighted) c = Color.Lerp(c, TargetColor, 0.25f + 0.45f * pulse);
                renderers[i].material.color = c;
            }
        }

        void RestoreBase()
        {
            tinted = false;
            if (renderers == null) return;
            for (int i = 0; i < renderers.Length; i++)
                renderers[i].material.color = baseColors[i];
        }
    }
}
