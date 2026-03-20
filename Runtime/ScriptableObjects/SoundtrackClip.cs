using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace skner.Soundtrack.Models
{
    /// <summary>
    /// The main representation of a Soundtrack, which contains several <see cref="SoundtrackLayer"/>s of audio clips, each with its own metadata.
    /// </summary>
    [Serializable]
    public class SoundtrackClip : ScriptableObject
    {

        public List<SoundtrackLayer> SoundtrackLayers;

        private SoundtrackLayer _mainSoundtrackLayer;
        public SoundtrackLayer MainSoundtrackLayer => _mainSoundtrackLayer ??= SoundtrackLayers.FirstOrDefault();

        public List<SoundtrackSequence> SoundtrackSequences;

    }
}