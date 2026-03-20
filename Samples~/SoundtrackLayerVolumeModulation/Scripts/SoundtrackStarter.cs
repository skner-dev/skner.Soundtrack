using skner.Soundtrack.Components;
using skner.Soundtrack.Models;
using System.Linq;
using UnityEngine;

namespace skner.Soundtrack.Samples.SoundtrackLayerVolumeModulation
{
    public class SoundtrackStarter : MonoBehaviour
    {

        [SerializeField] private SoundtrackPlayer _soundtrackPlayer;

        [SerializeField] private SoundtrackClip _soundtrackClip;

        private void Start()
        {
            _soundtrackPlayer.LoadSoundtrackClip(_soundtrackClip);
            _soundtrackPlayer.ScheduleSoundtrackSequence(_soundtrackClip.SoundtrackSequences.First());
            _soundtrackPlayer.PlaySoundtrack();
        }

    }
}
