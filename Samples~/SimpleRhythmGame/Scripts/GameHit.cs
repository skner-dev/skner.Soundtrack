using System;

namespace skner.Soundtrack.Samples.SimpleRhythmGame
{
    [Serializable]
    public struct GameHit
    {
        public GameNote NoteHit;
        public float HitError;
    }
}
