using skner.Soundtrack.Models;
using System.Collections.Generic;
using UnityEngine;

namespace skner.Soundtrack.Samples.SimpleRhythmGame
{
    [CreateAssetMenu(fileName = "GameMap", menuName = "ScriptableObjects/GameMap", order = 1)]
    public class GameMap : ScriptableObject
    {
        public SoundtrackClip SoundtrackClip;
        public List<GameNote> Notes;
    }
}
