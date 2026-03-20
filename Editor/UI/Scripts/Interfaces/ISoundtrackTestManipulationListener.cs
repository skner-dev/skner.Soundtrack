using skner.Soundtrack.Editor.Models;
using System;

namespace skner.Soundtrack.Editor.Interfaces
{
    public interface ISoundtrackTestManipulationListener
    {
        void OnSoundtrackPlaybackSetSamples(int samples);
        void OnSoundtrackPlaybackIncrementSamples(int samples);
        void OnSoundtrackPlaybackResume();
        void OnSoundtrackPlaybackPause();
        void OnSoundtrackLayerVolumeChange(SerializedSoundtrackLayerWrapper serializedSoundtrackLayerWrapper, float newVolume);
        void OnSoundtrackSequenceSchedule(SerializedSoundtrackSequenceWrapper serializedSoundtrackSequenceWrapper);
        void OnSoundtrackSequenceClear(SerializedSoundtrackSequenceWrapper serializedSoundtrackSequenceWrapper);
    }
}
