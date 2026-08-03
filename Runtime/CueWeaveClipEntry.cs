using System;
using UnityEngine;

namespace CueWeave
{
    [Serializable]
    public sealed class CueWeaveClipEntry
    {
        [SerializeField]
        private string clipId = string.Empty;

        [SerializeField]
        private AudioClip clip = null;

        public string ClipId => clipId;

        public AudioClip Clip => clip;
    }
}