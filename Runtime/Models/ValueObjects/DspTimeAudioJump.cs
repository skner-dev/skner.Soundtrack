using UnityEngine;

namespace skner.Soundtrack.Models
{
    /// <summary>
    /// Holds <see cref="AudioSettings"/>'s DSP Time for an engaged <see cref="SoundtrackJump"/>.
    /// </summary>
    public struct DspTimeAudioJump
    {

        public double JumpStartDspTime;

        public double JumpPointDspTime;

        public double JumpEndDspTime;

        public DspTimeAudioJump(double transitionStartDspTime, double transitionPointDspTime, double transitionEndDspTime)
        {
            JumpStartDspTime = transitionStartDspTime;
            JumpPointDspTime = transitionPointDspTime;
            JumpEndDspTime = transitionEndDspTime;
        }
    }
}
