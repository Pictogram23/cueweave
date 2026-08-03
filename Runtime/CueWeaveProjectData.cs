using System;

namespace CueWeave
{
    [Serializable]
    public sealed class CueWeaveProjectData
    {
        public int formatVersion;
        public CueWeaveEventData[] events =
            Array.Empty<CueWeaveEventData>();
    }

    [Serializable]
    public sealed class CueWeaveEventData
    {
        public string name = string.Empty;
        public CueWeaveActionData[] actions =
            Array.Empty<CueWeaveActionData>();
    }

    [Serializable]
    public sealed class CueWeaveActionData
    {
        public string type = string.Empty;
        public string clipId = string.Empty;
        public float volume = 1.0f;
        public float pitch = 1.0f;
    }
}
