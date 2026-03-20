using skner.Soundtrack.Components;
using System.Linq;
using UnityEngine;

namespace skner.Soundtrack.Samples.SoundtrackLayerVolumeModulation
{
    public class SoundtrackVolumeModulator : MonoBehaviour
    {

        [SerializeField] private SoundtrackPlayer _soundtrackPlayer;

        private bool _isIndoors;
        private float _indoorOutdoorRatio = 0f;

        private void Update()
        {
            var targetRatio = _isIndoors ? 1 : -1;
            _indoorOutdoorRatio = Mathf.Clamp01(_indoorOutdoorRatio + (targetRatio * Time.deltaTime));

            var indoorChannel = _soundtrackPlayer.Channels.ElementAt(1);
            var outdoorChannel = _soundtrackPlayer.Channels.ElementAt(2);

            indoorChannel.AudioSourceContainer.Volume = _indoorOutdoorRatio;
            outdoorChannel.AudioSourceContainer.Volume = 1 - _indoorOutdoorRatio;
        }

        public void SetIndoors(bool isIndoors)
        {
            _isIndoors = isIndoors;
        }

    }
}
