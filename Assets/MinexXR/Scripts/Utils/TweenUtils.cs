using System;
using System.Collections;
using UnityEngine;

namespace MinexXR
{
    /// <summary>
    /// Corrutinas de animación reutilizables basadas en tiempo. Evita repetir el
    /// bucle "acumular Time.deltaTime hasta una duración e interpolar" en cada
    /// controlador.
    /// </summary>
    public static class TweenUtils
    {
        /// <summary>
        /// Interpola durante <paramref name="duration"/> segundos, invocando
        /// <paramref name="onUpdate"/> cada frame con un factor normalizado en [0, 1]
        /// (suavizado con SmoothStep cuando <paramref name="smooth"/> es true).
        /// Garantiza una última llamada con 1 y ejecuta <paramref name="onComplete"/> al terminar.
        /// </summary>
        public static IEnumerator Tween(float duration, Action<float> onUpdate, Action onComplete = null, bool smooth = true)
        {
            float t = 0f;
            while (t < duration)
            {
                t += Time.deltaTime;
                float k = duration > 0f ? Mathf.Clamp01(t / duration) : 1f;
                onUpdate(smooth ? Mathf.SmoothStep(0f, 1f, k) : k);
                yield return null;
            }
            onUpdate(1f);
            onComplete?.Invoke();
        }
    }
}
