using skner.Soundtrack.Components;
using skner.Soundtrack.Editor.Interfaces;
using skner.Soundtrack.Editor.Models;
using skner.Soundtrack.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace skner.Soundtrack.Editor.Services
{
    /// <summary>
    /// A service that hosts and manages the <see cref="SoundtrackPlayer"/> when testing through the soundtrack editor.
    /// </summary>
    /// <remarks>
    /// It controls the underlying <see cref="SoundtrackPlayer"/> by listening to soundtrack editor events.
    /// </remarks>
    public class SoundtrackTestPlaybackService : ISoundtrackLayerSelectListener, ISoundtrackTestManipulationListener, ISoundtrackEditorViewUpdateListener
    {

        public Action<SoundtrackFrameContext> OnForceRefresh;

        private readonly GameObject _soundtrackPlayerObject;
        private readonly SoundtrackPlayer _soundtrackPlayer;
        private readonly List<SoundtrackChannel> _soundtrackChannels = new();

        private int _selectedLayerIndex = 0;

        private readonly float _fadeDuration = 0.2f;

        private bool _isFadingIn = false;
        private float _fadeInStartTime;

        private bool _isFadingOut = false;
        private float _fadeOutStartTime;

        public SoundtrackTestPlaybackService(SoundtrackClip soundtrackClip)
        {
            _soundtrackPlayerObject = new GameObject("Editor Soundtrack Player");
            _soundtrackPlayerObject.hideFlags = HideFlags.HideAndDontSave;
            _soundtrackPlayer = _soundtrackPlayerObject.AddComponent<SoundtrackPlayer>();

            foreach (var soundtrackLayer in soundtrackClip.SoundtrackLayers)
            {
                var index = soundtrackClip.SoundtrackLayers.IndexOf(soundtrackLayer);
                var channelGameObject = new GameObject($"Editor Soundtrack Channel #{index + 1}");
                channelGameObject.hideFlags = HideFlags.HideAndDontSave;

                var channel = channelGameObject.AddComponent<SoundtrackChannel>();
                channelGameObject.transform.parent = _soundtrackPlayerObject.transform;
                _soundtrackChannels.Add(channel);
            }

            _soundtrackPlayer.Initialize();
            _soundtrackChannels.ForEach(channel => channel.Initialize());

            _soundtrackPlayer.LoadSoundtrackClip(soundtrackClip);
        }

        ~SoundtrackTestPlaybackService()
        {
            Dispose();
        }

        public void OnSoundtrackLayerSelect(SerializedSoundtrackLayerWrapper selectedSoundtrackLayer)
        {
            _selectedLayerIndex = selectedSoundtrackLayer.EntityIndex;

            var soundtrackChannel = _soundtrackChannels.ElementAtOrDefault(_selectedLayerIndex);

            if (soundtrackChannel != null)
                OnForceRefresh?.Invoke(soundtrackChannel.GenerateSoundtrackFrameContext(AudioSettings.dspTime, _soundtrackPlayer.LoadedSoundtrackClip));
        }

        public void OnSoundtrackLayerUnselect() { }

        public void SubscribeToOnFixedUpdate(Action<SoundtrackFrameContext> action)
        {
            _soundtrackChannels[_selectedLayerIndex].OnAudioFrame += action;
        }

        public void OnSoundtrackEditorEditView()
        {
            OnSoundtrackPlaybackPause();
            OnSoundtrackSequenceClear();
        }

        public void OnSoundtrackEditorTestView()
        {
            _soundtrackChannels.ForEach(channel => channel.AudioSourceContainer.Volume = 1f);
        }

        public void OnSoundtrackPlaybackSetSamples(int samples)
        {
            _soundtrackPlayer.SetLocalSamples(samples);
        }

        public void OnSoundtrackPlaybackIncrementSamples(int samples)
        {
            _soundtrackPlayer.SetLocalSamples(_soundtrackPlayer.MainSoundtrackChannel.Playback.CurrentLocalSamples + samples);
        }

        public void OnSoundtrackPlaybackResume()
        {
            _soundtrackPlayer.ResumeSoundtrack();
            StartFadeIn();
        }

        public void OnSoundtrackPlaybackPause()
        {
            StartFadeOut();
        }

        public void Update()
        {
            UpdateSoundtrackChannels();
            UpdatePlaybackFade();
        }

        public SoundtrackFrameContext ExtractContextFromCurrentFrame()
        {
            return _soundtrackPlayer.MainSoundtrackChannel.GenerateSoundtrackFrameContext(AudioSettings.dspTime, _soundtrackPlayer.LoadedSoundtrackClip);
        }

        private void StartFadeIn()
        {
            _isFadingIn = true;
            _isFadingOut = false;
            _fadeInStartTime = (float)EditorApplication.timeSinceStartup;
        }

        private void StartFadeOut()
        {
            _isFadingIn = false;
            _isFadingOut = true;
            _fadeOutStartTime = (float)EditorApplication.timeSinceStartup;
        }

        private void UpdateSoundtrackChannels()
        {
            _soundtrackPlayer.Update();
        }

        private void UpdatePlaybackFade()
        {
            if (_soundtrackPlayer == null || !_soundtrackPlayer.MainSoundtrackChannel.Playback.IsPlaying) return;

            if (_isFadingIn)
                UpdateFadeIn();

            if (_isFadingOut)
                UpdateFadeOut();
        }

        private void UpdateFadeIn()
        {
            float currentTime = (float)EditorApplication.timeSinceStartup;
            float elapsed = currentTime - _fadeInStartTime;

            if (elapsed >= _fadeDuration)
            {
                // Fade complete
                SetVolumeMultiplier(1f);
                _isFadingIn = false;
            }
            else
            {
                // Lerp the volume
                float progress = elapsed / _fadeDuration;
                float currentVolume = Mathf.Lerp(0f, 1f, progress);
                SetVolumeMultiplier(currentVolume);
            }
        }

        private void UpdateFadeOut()
        {
            float currentTime = (float)EditorApplication.timeSinceStartup;
            float elapsed = currentTime - _fadeOutStartTime;

            if (elapsed >= _fadeDuration)
            {
                // Fade complete
                SetVolumeMultiplier(0f);
                _isFadingOut = false;

                _soundtrackPlayer.PauseSoundtrack();
            }
            else
            {
                // Lerp the volume
                float progress = elapsed / _fadeDuration;
                float currentVolume = Mathf.Lerp(1f, 0f, progress);
                SetVolumeMultiplier(currentVolume);
            }
        }

        private void SetVolumeMultiplier(float multiplier)
        {
            foreach (SoundtrackChannel soundtrackChannel in _soundtrackPlayer.Channels)
            {
                soundtrackChannel.AudioSourceContainer.MainVolumeMultiplier = multiplier;
            }
        }

        public void OnSoundtrackLayerVolumeChange(SerializedSoundtrackLayerWrapper serializedSoundtrackLayerWrapper, float newVolume)
        {
            var channel = GetChannelbyIndex(serializedSoundtrackLayerWrapper.EntityIndex);
            channel.AudioSourceContainer.Volume = newVolume;
        }

        private SoundtrackChannel GetChannelbyIndex(int index)
        {
            var channel = _soundtrackChannels.ElementAtOrDefault(index);

            if (channel == null) throw new InvalidOperationException($"Test Soundtrack Player does not have a channel in the expected index of {index}.");

            return channel;
        }

        public void OnSoundtrackSequenceSchedule(SerializedSoundtrackSequenceWrapper serializedSoundtrackSequenceWrapper)
        {
            _soundtrackPlayer.ScheduleSoundtrackSequence(serializedSoundtrackSequenceWrapper.Entity);
        }

        public void OnSoundtrackSequenceClear(SerializedSoundtrackSequenceWrapper serializedSoundtrackSequenceWrapper = null)
        {
            _soundtrackPlayer.ClearSoundtrackSequence();
        }

        public void Dispose()
        {
            if (_soundtrackPlayer != null)
            {
                _soundtrackPlayer.MainSoundtrackChannel.Dispose();
                _soundtrackPlayer.StopSoundtrack();
            }

            if (_soundtrackPlayerObject != null)
            {
                UnityEngine.Object.DestroyImmediate(_soundtrackPlayerObject);
            }
        }

    }
}
