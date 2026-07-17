using UnityEngine;

namespace MinexXR
{
    /// <summary>
    /// Retroalimentación sonora generada por código (sin assets de audio):
    /// tonos para acción correcta, incorrecta y actividad completada.
    /// </summary>
    public class AudioFeedback : MonoBehaviour
    {
        AudioSource source;
        AudioClip correctClip, wrongClip, completeClip;

        void Awake()
        {
            source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 0f;
            source.volume = 0.7f;

            correctClip = BuildClip("minex_ok", new[] { (660f, 0.09f), (880f, 0.14f) });
            wrongClip = BuildClip("minex_error", new[] { (240f, 0.12f), (180f, 0.18f) });
            completeClip = BuildClip("minex_done", new[] { (523f, 0.11f), (659f, 0.11f), (784f, 0.2f) });
        }

        public void PlayCorrect() => Play(correctClip);
        public void PlayWrong() => Play(wrongClip);
        public void PlayComplete() => Play(completeClip);

        void Play(AudioClip clip)
        {
            if (clip != null && source != null) source.PlayOneShot(clip);
        }

        static AudioClip BuildClip(string name, (float freq, float dur)[] segments)
        {
            const int rate = 44100;
            const float amplitude = 0.35f;

            int total = 0;
            foreach (var s in segments) total += Mathf.CeilToInt(s.dur * rate);

            var data = new float[total];
            int offset = 0;
            foreach (var (freq, dur) in segments)
            {
                int n = Mathf.CeilToInt(dur * rate);
                int env = Mathf.Min(n / 4, Mathf.CeilToInt(0.008f * rate));
                for (int i = 0; i < n; i++)
                {
                    float e = 1f;
                    if (i < env) e = i / (float)env;
                    else if (i > n - env) e = (n - i) / (float)env;
                    data[offset + i] = Mathf.Sin(2f * Mathf.PI * freq * i / rate) * amplitude * e;
                }
                offset += n;
            }

            var clip = AudioClip.Create(name, total, 1, rate, false);
            if (!clip.SetData(data, 0))
            {
                Debug.LogWarning($"[MINEX XR] No se pudieron cargar las muestras del tono '{name}'; se omitirá su reproducción.");
                return null;
            }
            return clip;
        }
    }
}
