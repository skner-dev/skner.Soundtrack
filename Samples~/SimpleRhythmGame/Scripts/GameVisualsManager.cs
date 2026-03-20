using skner.Soundtrack.Components;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace skner.Soundtrack.Samples.SimpleRhythmGame
{
    public class GameVisualsManager : MonoBehaviour
    {

        [SerializeField] private GameManager _gameManager;
        [SerializeField] private SoundtrackPlayer _soundtrackPlayer;
        [SerializeField] private GameNoteVisuals _gameNoteVisualPrefab;
        [SerializeField] private Transform _gameNoteVisualsContainer;

        private readonly List<GameNoteVisuals> _activeGameNotes = new();

        private void OnEnable()
        {
            _gameManager.OnHit += HandleNoteHit;
            _gameManager.OnNoteExpire += HandleNoteExpire;
        }

        private void OnDisable()
        {
            _gameManager.OnHit -= HandleNoteHit;
            _gameManager.OnNoteExpire -= HandleNoteExpire;
        }

        private void Start()
        {
            foreach (var activeGameNote in _gameManager.ActiveNotes)
            {
                var spawnedGameNoteVisuals = Instantiate(_gameNoteVisualPrefab, _gameNoteVisualsContainer);

                spawnedGameNoteVisuals.GameNote = activeGameNote;
                spawnedGameNoteVisuals.SoundtrackPlayer = _soundtrackPlayer;

                _activeGameNotes.Add(spawnedGameNoteVisuals);
            }
        }

        private void HandleNoteHit(GameHit hit)
        {
            HitGameNote(hit.NoteHit);
        }

        private void HandleNoteExpire(GameNote gameNote)
        {
            DestroyGameNote(gameNote);
        }

        private void HitGameNote(GameNote gameNote)
        {
            var noteToHit = _activeGameNotes.SingleOrDefault(activeNote => activeNote.GameNote.Equals(gameNote));

            if (noteToHit != null) noteToHit.Hit();
        }

        private void DestroyGameNote(GameNote gameNote)
        {
            var noteToHit = _activeGameNotes.SingleOrDefault(activeNote => activeNote.GameNote.Equals(gameNote));
            
            if (noteToHit != null) Destroy(noteToHit.gameObject);
        }

    }
}
