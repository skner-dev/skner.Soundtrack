using skner.Soundtrack.Components;
using System.Collections;
using UnityEngine;

namespace skner.Soundtrack.Samples.SimpleRhythmGame
{
    [RequireComponent(typeof(SpriteRenderer), typeof(ParticleSystem), typeof(AudioSource))]
    public class GameNoteVisuals : MonoBehaviour
    {

        private readonly float[] _trackYPositions = { -3, -1, 1, 3 };
        private readonly float _spacingMultiplier = 7f;
        private readonly float _spacingOffset = -3f;

        public SoundtrackPlayer SoundtrackPlayer { get; set; }
        public GameNote GameNote { get; set; }

        private SpriteRenderer _spriteRenderer;
        private ParticleSystem _particleSystem;
        private AudioSource _audioSource;

        private void Awake()
        {
            _spriteRenderer = GetComponent<SpriteRenderer>();
            _particleSystem = GetComponent<ParticleSystem>();
            _audioSource = GetComponent<AudioSource>();
        }

        private void Update()
        {
            if (!_spriteRenderer.enabled) return;

            var currentSeconds = SoundtrackPlayer.MainSoundtrackChannel.Playback.CurrentLocalTime;
            var gameNoteSeconds = GameNote.BeatPosition * SoundtrackPlayer.MainSoundtrackChannel.SoundtrackLayer.SecondsPerBeat;
            var distanceSeconds = gameNoteSeconds - currentSeconds;

            transform.position = new Vector2(_trackYPositions[GameNote.Track], (distanceSeconds * _spacingMultiplier) + _spacingOffset);
        }

        public void Hit()
        {
            StartCoroutine(HitAndDestroyCoroutine());
        }

        private IEnumerator HitAndDestroyCoroutine()
        {
            _spriteRenderer.enabled = false;
            _particleSystem.Play();
            _audioSource.Play();
            yield return new WaitForSeconds(_particleSystem.main.duration);
            Destroy(this.gameObject);
        }

    }
}
