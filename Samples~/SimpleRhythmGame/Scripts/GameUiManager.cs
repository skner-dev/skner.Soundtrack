using TMPro;
using UnityEngine;

namespace skner.Soundtrack.Samples.SimpleRhythmGame
{
    public class GameUiManager : MonoBehaviour
    {

        [SerializeField] private GameManager _gameManager;

        [SerializeField] private TMP_Text _scoreText;

        private void Update()
        {
            _scoreText.text = $"Score: {_gameManager.Score}";
        }

    }
}
