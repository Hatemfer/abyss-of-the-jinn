using UnityEngine;

namespace AbyssOfTheJinn.Core
{
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        private AudioSource _musicSource;
        private AudioSource _sfxSource;

        private AudioClip _coinClip;
        private AudioClip _bubbleClip;
        private AudioClip _shockClip;
        private AudioClip _jinnSummonClip;
        private AudioClip _correctClip;
        private AudioClip _wrongClip;
        private AudioClip _winClip;
        private AudioClip _gameOverClip;
        private AudioClip _clickClip;
        private AudioClip _oceanMusic;

        public static AudioManager EnsureExists()
        {
            if (Instance != null) return Instance;
            var go = new GameObject("AudioManager");
            return go.AddComponent<AudioManager>();
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            _musicSource = gameObject.AddComponent<AudioSource>();
            _musicSource.loop = true;
            _musicSource.playOnAwake = false;

            _sfxSource = gameObject.AddComponent<AudioSource>();
            _sfxSource.loop = false;
            _sfxSource.playOnAwake = false;

            BuildProceduralClips();
            ApplyVolumes();

            _musicSource.clip = _oceanMusic;
            _musicSource.Play();
        }

        public void ApplyVolumes()
        {
            if (_musicSource != null) _musicSource.volume = GameSettings.MusicVolume * 0.32f;
            if (_sfxSource != null) _sfxSource.volume = GameSettings.SfxVolume;
        }

        public void PlayCoin() => PlaySfx(_coinClip);
        public void PlayBubble() => PlaySfx(_bubbleClip);
        public void PlayShock() => PlaySfx(_shockClip);
        public void PlayJinnSummon() => PlaySfx(_jinnSummonClip);
        public void PlayCorrect() => PlaySfx(_correctClip);
        public void PlayWrong() => PlaySfx(_wrongClip);
        public void PlayWin() => PlaySfx(_winClip);
        public void PlayGameOver() => PlaySfx(_gameOverClip);
        public void PlayClick() => PlaySfx(_clickClip);

        private void PlaySfx(AudioClip clip)
        {
            if (_sfxSource == null || clip == null) return;
            _sfxSource.volume = GameSettings.SfxVolume;
            _sfxSource.PlayOneShot(clip);
        }

        private void BuildProceduralClips()
        {
            _coinClip = CreateNotes("Coin", new[] { 987.77f, 1318.51f }, 0.16f, 0.35f);
            _bubbleClip = CreateSweep("Bubble", 300f, 920f, 0.22f, 0.38f);
            _shockClip = CreateSweep("Shock", 220f, 80f, 0.28f, 0.50f);
            _jinnSummonClip = CreateNotes("JinnSummon", new[] { 293.66f, 349.23f, 440f, 554.37f, 587.33f }, 0.65f, 0.42f);
            _correctClip = CreateNotes("Correct", new[] { 523.25f, 659.25f, 783.99f }, 0.32f, 0.42f);
            _wrongClip = CreateNotes("Wrong", new[] { 246.94f, 196.00f }, 0.34f, 0.45f);
            _winClip = CreateNotes("Win", new[] { 440f, 554.37f, 659.25f, 880f, 1108.73f }, 0.78f, 0.46f);
            _gameOverClip = CreateNotes("GameOver", new[] { 329.63f, 293.66f, 246.94f, 196.00f }, 0.75f, 0.45f);
            _clickClip = CreateNotes("Click", new[] { 680f }, 0.05f, 0.28f);
            _oceanMusic = CreateUnderwaterPad();
        }

        private AudioClip CreateSweep(string name, float f0, float f1, float dur, float gain)
        {
            int sr = 22050;
            int n = Mathf.Max(1, Mathf.FloorToInt(sr * dur));
            float[] data = new float[n];
            float phase = 0f;

            for (int i = 0; i < n; i++)
            {
                float p = (float)i / n;
                phase += 2f * Mathf.PI * Mathf.Lerp(f0, f1, p) / sr;
                data[i] = Mathf.Sin(phase) * Mathf.Sin(p * Mathf.PI) * gain;
            }

            var clip = AudioClip.Create(name, n, 1, sr, false);
            clip.SetData(data, 0);
            return clip;
        }

        private AudioClip CreateNotes(string name, float[] freqs, float dur, float gain)
        {
            int sr = 22050;
            int n = Mathf.Max(1, Mathf.FloorToInt(sr * dur));
            float[] data = new float[n];
            int seg = Mathf.Max(1, n / freqs.Length);

            for (int i = 0; i < n; i++)
            {
                int idx = Mathf.Min(freqs.Length - 1, i / seg);
                float t = (float)i / sr;
                float local = (float)(i % seg) / seg;
                data[i] = Mathf.Sin(2f * Mathf.PI * freqs[idx] * t) * Mathf.Sin(local * Mathf.PI) * gain;
            }

            var clip = AudioClip.Create(name, n, 1, sr, false);
            clip.SetData(data, 0);
            return clip;
        }

        private AudioClip CreateUnderwaterPad()
        {
            int sr = 22050;
            float dur = 6f;
            int n = Mathf.FloorToInt(sr * dur);
            float[] data = new float[n];

            for (int i = 0; i < n; i++)
            {
                float t = (float)i / sr;
                float swell = 0.65f + 0.35f * Mathf.Sin(2f * Mathf.PI * (1f / dur) * t);
                float wave =
                    0.42f * Mathf.Sin(2f * Mathf.PI * 73.42f * t) +
                    0.30f * Mathf.Sin(2f * Mathf.PI * 110.00f * t) +
                    0.18f * Mathf.Sin(2f * Mathf.PI * 174.61f * t) +
                    0.10f * Mathf.Sin(2f * Mathf.PI * 277.18f * t);
                data[i] = wave * swell * 0.25f;
            }

            var clip = AudioClip.Create("OceanAmbience", n, 1, sr, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
