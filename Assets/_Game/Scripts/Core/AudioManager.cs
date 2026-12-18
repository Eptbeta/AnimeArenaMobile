using UnityEngine;

namespace AnimeArena.Core
{
    /// <summary>
    /// AssetRegistry'de özel AudioClip varsa onu oynatır; yoksa açılışta prosedürel
    /// sentez ses efektleri üretir. Böylece proje sıfır dış dosya ile bile sesli çalışır.
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        public bool SoundEnabled { get; private set; } = true;

        private AudioSource _sfxSource;
        private AudioSource _bgmSource;
        private AssetRegistry _assets;

        private AudioClip _procHit;
        private AudioClip _procSlash;
        private AudioClip _procDash;
        private AudioClip _procUlt;
        private AudioClip _procTimeStop;
        private AudioClip _procLevelUp;
        private AudioClip _procHurt;
        private AudioClip _procXp;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;

            _sfxSource = gameObject.AddComponent<AudioSource>();
            _sfxSource.playOnAwake = false;

            _bgmSource = gameObject.AddComponent<AudioSource>();
            _bgmSource.playOnAwake = false;
            _bgmSource.loop = true;
            _bgmSource.volume = 0.28f;

            BuildProceduralClips();
        }

        public void SetRegistry(AssetRegistry registry)
        {
            _assets = registry;
        }

        public bool ToggleSound()
        {
            SoundEnabled = !SoundEnabled;
            if (!SoundEnabled) _bgmSource.Pause();
            else if (_bgmSource.clip != null) _bgmSource.UnPause();
            return SoundEnabled;
        }

        public void StartBgm()
        {
            if (_assets != null && _assets.battleBgm != null)
            {
                _bgmSource.clip = _assets.battleBgm;
                if (SoundEnabled && !_bgmSource.isPlaying) _bgmSource.Play();
            }
        }

        public void StopBgm()
        {
            _bgmSource.Stop();
        }

        public void PlayHit() => PlayClip(_assets != null ? _assets.sfxHit : null, _procHit, 0.25f, Random.Range(0.92f, 1.12f));
        public void PlaySlash() => PlayClip(_assets != null ? _assets.sfxSlash : null, _procSlash, 0.35f, Random.Range(0.95f, 1.08f));
        public void PlayDash() => PlayClip(_assets != null ? _assets.sfxDash : null, _procDash, 0.45f, 1f);
        public void PlayUlt() => PlayClip(_assets != null ? _assets.sfxUlt : null, _procUlt, 0.65f, 1f);
        public void PlayTimeStop() => PlayClip(_assets != null ? _assets.sfxTimeStop : null, _procTimeStop, 0.65f, 1f);
        public void PlayLevelUp() => PlayClip(_assets != null ? _assets.sfxLevelUp : null, _procLevelUp, 0.55f, 1f);
        public void PlayHurt() => PlayClip(_assets != null ? _assets.sfxHurt : null, _procHurt, 0.5f, 1f);
        public void PlayXp(int combo) => PlayClip(null, _procXp, 0.22f, Mathf.Min(1.6f, 0.95f + combo * 0.015f));

        private void PlayClip(AudioClip custom, AudioClip fallback, float volume, float pitch)
        {
            if (!SoundEnabled) return;
            AudioClip clip = custom != null ? custom : fallback;
            if (clip == null) return;
            _sfxSource.pitch = pitch;
            _sfxSource.PlayOneShot(clip, volume);
        }

        private void BuildProceduralClips()
        {
            _procHit = MakeSweep("Hit", 0.06f, 260f, 90f, 0.35f);
            _procSlash = MakeSweep("Slash", 0.11f, 440f, 120f, 0.35f);
            _procDash = MakeSweep("Dash", 0.12f, 320f, 880f, 0.4f);
            _procUlt = MakeSweep("Ult", 0.45f, 150f, 540f, 0.55f);
            _procTimeStop = MakeSweep("TimeStop", 0.55f, 960f, 110f, 0.55f);
            _procLevelUp = MakeSweep("LevelUp", 0.26f, 520f, 1040f, 0.45f);
            _procHurt = MakeSweep("Hurt", 0.14f, 170f, 60f, 0.45f);
            _procXp = MakeSweep("Xp", 0.07f, 560f, 780f, 0.25f);
        }

        private static AudioClip MakeSweep(string name, float duration, float startHz, float endHz, float amp)
        {
            const int sampleRate = 22050;
            int samples = Mathf.Max(64, Mathf.RoundToInt(sampleRate * duration));
            float[] data = new float[samples];
            float phase = 0f;
            for (int i = 0; i < samples; i++)
            {
                float t = (float)i / samples;
                float hz = Mathf.Lerp(startHz, endHz, t);
                phase += (2f * Mathf.PI * hz) / sampleRate;
                float env = (1f - t) * (1f - t);
                data[i] = Mathf.Sin(phase) * amp * env;
            }
            var clip = AudioClip.Create(name, samples, 1, sampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
