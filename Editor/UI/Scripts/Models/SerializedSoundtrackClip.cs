using skner.Soundtrack.Editor.Extensions;
using skner.Soundtrack.Models;
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace skner.Soundtrack.Editor.Models
{
    public class SerializedSoundtrackClip : SerializedObject
    {

        public static SerializedSoundtrackClip CreateFromAudioClips(AudioClip[] audioClips)
        {
            if (audioClips == null || audioClips.Length == 0) throw new ArgumentException("Cannot create a SoundtrackClip from an empty or null AudioClip array.");

            var soundtrackClip = ScriptableObject.CreateInstance<SoundtrackClip>();
            soundtrackClip.SoundtrackLayers = new List<SoundtrackLayer>();
            soundtrackClip.SoundtrackSequences = new List<SoundtrackSequence>();

            var serializedSoundtrackClip = new SerializedSoundtrackClip(soundtrackClip);

            foreach (var audioClip in audioClips)
            {
                serializedSoundtrackClip.InsertSoundtrackLayer(audioClip);
            }

            return serializedSoundtrackClip;
        }

        public SoundtrackClip SoundtrackClip { get; private set; }

        public SerializedProperty SerializedSoundtrackLayerList => this.FindProperty("SoundtrackLayers");
        public SerializedProperty SerializedSoundtrackSequenceList => this.FindProperty("SoundtrackSequences");

        public SerializedSoundtrackClip(SoundtrackClip soundtrackClip) : base(soundtrackClip)
        {
            SoundtrackClip = soundtrackClip;
        }

        public SerializedSoundtrackLayerWrapper GetSoundtrackLayerAtIndex(int index)
        {
            return new SerializedSoundtrackLayerWrapper(SerializedSoundtrackLayerList.GetArrayElementAtIndex(index), index, this);
        }

        public void InsertSoundtrackLayer(AudioClip audioClip = null)
        {
            var indexOfAddedElement = SerializedSoundtrackLayerList.AddElementToSerializedSoundtrackEntityList();
            var addedSerializedSoundtrackLayer = GetSoundtrackLayerAtIndex(indexOfAddedElement);
            addedSerializedSoundtrackLayer.ResetToDefaultValues();

            addedSerializedSoundtrackLayer.AudioClipProperty.objectReferenceValue = audioClip;
            addedSerializedSoundtrackLayer.SerializedSoundtrackClip.ApplyModifiedProperties();
        }

        public void DeleteSoundtrackLayerAtIndex(int index)
        {
            SerializedSoundtrackLayerList.DeleteElementFromSerializedSoundtrackEntityList(index);
        }

        public SerializedSoundtrackSequenceWrapper GetSoundtrackSequenceAtIndex(int index)
        {
            return new SerializedSoundtrackSequenceWrapper(SerializedSoundtrackSequenceList.GetArrayElementAtIndex(index), index, this);
        }

        public void InsertSoundtrackSequence()
        {
            var indexOfAddedElement = SerializedSoundtrackSequenceList.AddElementToSerializedSoundtrackEntityList();
            var addedSerializedSoundtrackSequence = GetSoundtrackSequenceAtIndex(indexOfAddedElement);
            addedSerializedSoundtrackSequence.ResetToDefaultValues();
        }

        public void DeleteSoundtrackSequenceAtIndex(int index)
        {
            SerializedSoundtrackSequenceList.DeleteElementFromSerializedSoundtrackEntityList(index);
        }
    }
}
