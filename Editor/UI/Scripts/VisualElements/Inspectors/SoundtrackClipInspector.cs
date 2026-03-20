using skner.Soundtrack.Editor.Extensions;
using skner.Soundtrack.Editor.Interfaces;
using skner.Soundtrack.Editor.Models;
using UnityEngine.UIElements;

namespace skner.Soundtrack.Editor
{
    public class SoundtrackClipInspector : VisualElement, ISoundtrackClipLoadListener, ISoundtrackLayerSelectListener
    {

        private readonly Label _soundtrackClipInfo;
        private readonly Label _soundtrackLayerInfo;

        public SoundtrackClipInspector()
        {
            name = "soundtrack-clip-info";
            this.AddToClassList("soundtrack-clip-info");

            _soundtrackClipInfo = this.AddNew<Label>(name: "soundtrack-clip-info-label", classNames: "soundtrack-clip-info-label");
            _soundtrackLayerInfo = this.AddNew<Label>(name: "soundtrack-layer-info-label", classNames: "soundtrack-layer-info-label");

            _soundtrackClipInfo.text = "No Soundtrack Clip Loaded";
            OnSoundtrackLayerUnselect();
        }

        public void OnSoundtrackClipLoad(SerializedSoundtrackClip loadedSerializedSoundtrackClip)
        {
            _soundtrackClipInfo.text = $"{loadedSerializedSoundtrackClip.SoundtrackClip.name}";
        }

        public void OnSoundtrackLayerSelect(SerializedSoundtrackLayerWrapper selectedSoundtrackLayer)
        {
            var audioClip = selectedSoundtrackLayer.Entity.AudioClip;

            if (audioClip == null)
            {
                _soundtrackLayerInfo.text = "No Audio Clip";
            }
            else
            {
                var channelType = audioClip.channels == 1 ? "Mono" : "Stereo";
                _soundtrackLayerInfo.text = $"{audioClip.name} • {audioClip.frequency} Hz • {channelType}";
            }
        }

        public void OnSoundtrackLayerUnselect()
        {
            _soundtrackLayerInfo.text = "No Soundtrack Layer Selected";
        }
    }
}
