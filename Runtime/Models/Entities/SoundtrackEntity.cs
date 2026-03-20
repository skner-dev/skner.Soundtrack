using System;
using UnityEngine;

namespace skner.Soundtrack.Models
{
    [Serializable]
    public abstract class SoundtrackEntity
    {

        /// <summary>
        /// Display name.
        /// </summary>
        public string Name;

        /// <summary>
        /// The color tag for this entity (editor only).
        /// </summary>
        [SerializeField]
        protected Color ColorTag;

    }
}
