using skner.Soundtrack.Components;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace skner.Soundtrack.Samples.SimpleRhythmGame
{
    public class GameManager : MonoBehaviour
    {

        public event Action<GameHit> OnHit;
        public event Action OnMiss;
        public event Action<GameNote> OnNoteExpire;

        public int Score { get; private set; } = 0;
        public List<GameNote> ActiveNotes { get; private set; }
        public List<GameNote> HitNotes { get; private set; } = new();
        public List<GameNote> ExpiredNotes { get; private set; } = new();
        public int Misses { get; private set; } = 0;

        [SerializeField] private float _minimumHitThreshold = 0.2f; // seconds

        [SerializeField] private GameMap _gameMap;
        [SerializeField] private SoundtrackPlayer _soundtrackPlayer;

        private void Awake()
        {
            ActiveNotes = new List<GameNote>(_gameMap.Notes);
        }

        private void Start()
        {
            _soundtrackPlayer.LoadSoundtrackClip(_gameMap.SoundtrackClip);
            _soundtrackPlayer.PlaySoundtrack(startSamples: 0, delaySeconds: 2f);
        }

        private void Update()
        {
            HandleInput();
            HandleExpiredNotes();
        }

        private void HandleInput()
        {
            if (Input.GetKeyDown(KeyCode.D)) RegisterHit(0);
            if (Input.GetKeyDown(KeyCode.F)) RegisterHit(1);
            if (Input.GetKeyDown(KeyCode.J)) RegisterHit(2);
            if (Input.GetKeyDown(KeyCode.K)) RegisterHit(3);
        }

        private void HandleExpiredNotes()
        {
            foreach (var expiredNote in ActiveNotes.Where(note => IsNoteExpired(note)).ToList())
            {
                ActiveNotes.Remove(expiredNote);
                ExpiredNotes.Add(expiredNote);

                OnNoteExpire?.Invoke(expiredNote);
            }
        }

        private bool IsNoteExpired(GameNote note)
        {
            var currentSeconds = _soundtrackPlayer.MainSoundtrackChannel.Playback.CurrentLocalTime;
            var noteSeconds = _soundtrackPlayer.MainSoundtrackChannel.SoundtrackLayer.SecondsPerBeat * note.BeatPosition;

            return noteSeconds < currentSeconds - _minimumHitThreshold;
        }

        private void RegisterHit(int track)
        {
            var currentSeconds = _soundtrackPlayer.MainSoundtrackChannel.Playback.CurrentLocalTime;

            var minimumHitSeconds = currentSeconds - _minimumHitThreshold;
            var maximumHitSeconds = currentSeconds + _minimumHitThreshold;

            var wasNoteFound = TryGetNoteInRange(minimumHitSeconds, maximumHitSeconds, track, out var gameNote);

            if (wasNoteFound)
            {
                var hitError = currentSeconds - gameNote.Value.BeatPosition * _soundtrackPlayer.MainSoundtrackChannel.SoundtrackLayer.SecondsPerBeat;

                ActiveNotes.Remove(gameNote.Value);
                HitNotes.Add(gameNote.Value);
                Score += 1000 - Mathf.RoundToInt(Mathf.Abs(hitError) * 100);

                OnHit?.Invoke(new GameHit() { NoteHit = gameNote.Value, HitError = hitError });
            }
            else
            {
                Misses++;
                OnMiss?.Invoke();
            }
        }

        private bool TryGetNoteInRange(float minimumHitSeconds, float maximumHitSeconds, int track, out GameNote? gameNote)
        {
            foreach (var candidateNote in ActiveNotes.Where(note => note.Track == track))
            {
                var candidateNoteSeconds = _soundtrackPlayer.MainSoundtrackChannel.SoundtrackLayer.SecondsPerBeat * candidateNote.BeatPosition;

                var isWithinRange = candidateNoteSeconds >= minimumHitSeconds && candidateNoteSeconds <= maximumHitSeconds;

                if (isWithinRange)
                {
                    gameNote = candidateNote;
                    return true;
                }
            }

            gameNote = null;
            return false;
        }
    }
}
