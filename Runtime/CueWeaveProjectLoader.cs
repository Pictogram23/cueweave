using System;
using UnityEngine;

namespace CueWeave
{
    public sealed class CueWeaveProjectLoader : MonoBehaviour
    {
        [Header("Project")]

        [SerializeField]
        private TextAsset projectFile = null;

        [Header("Playback")]

        [SerializeField]
        private CueWeaveClipEntry[] clips =
            Array.Empty<CueWeaveClipEntry>();

        private CueWeaveProjectData project;

        private void Awake()
        {
            LoadProject();
        }

        public void LoadProject()
        {
            if (projectFile == null)
            {
                Debug.LogError(
                    "CueWeave project file is not assigned.",
                    this
                );

                return;
            }

            project = JsonUtility.FromJson<CueWeaveProjectData>(
                projectFile.text
            );

            if (project == null)
            {
                Debug.LogError(
                    "Failed to read the CueWeave project file.",
                    this
                );

                return;
            }

            Debug.Log(
                $"CueWeave project loaded. Format version: {project.formatVersion}",
                this
            );
        }

        public void Trigger(string eventName)
        {
            if (project == null)
            {
                Debug.LogError(
                    "CueWeave project is not loaded.",
                    this
                );

                return;
            }

            CueWeaveEventData eventData = FindEvent(eventName);

            if (eventData == null)
            {
                Debug.LogWarning(
                    $"CueWeave event was not found: {eventName}",
                    this
                );

                return;
            }

            CueWeaveActionData[] actions =
                eventData.actions ?? Array.Empty<CueWeaveActionData>();

            foreach (CueWeaveActionData action in actions)
            {
                ExecuteAction(action);
            }
        }

        private CueWeaveEventData FindEvent(string eventName)
        {
            CueWeaveEventData[] events =
                project.events ?? Array.Empty<CueWeaveEventData>();

            foreach (CueWeaveEventData eventData in events)
            {
                if (eventData.name == eventName)
                {
                    return eventData;
                }
            }

            return null;
        }

        private void ExecuteAction(CueWeaveActionData action)
        {
            switch (action.type)
            {
                case "play":
                    PlayClip(action);
                    break;

                default:
                    Debug.LogWarning(
                        $"Unsupported CueWeave action: {action.type}",
                        this
                    );
                    break;
            }
        }

        private void PlayClip(CueWeaveActionData action)
        {
            AudioClip clip = FindClip(action.clipId);

            if (clip == null)
            {
                Debug.LogWarning(
                    $"CueWeave clip was not found: {action.clipId}",
                    this
                );

                return;
            }

            float volume = Mathf.Clamp01(action.volume);
            float pitch = Mathf.Clamp(action.pitch, 0.1f, 3.0f);

            GameObject playbackObject = new GameObject(
                $"CueWeave Audio: {action.clipId}"
            );
            playbackObject.transform.SetParent(transform, false);

            AudioSource playbackSource =
                playbackObject.AddComponent<AudioSource>();
            playbackSource.clip = clip;
            playbackSource.volume = volume;
            playbackSource.pitch = pitch;
            playbackSource.playOnAwake = false;
            playbackSource.loop = false;
            playbackSource.spatialBlend = 0.0f;
            playbackSource.Play();

            float playbackDuration = clip.length / pitch;
            Destroy(playbackObject, playbackDuration);
        }

        private AudioClip FindClip(string clipId)
        {
            foreach (CueWeaveClipEntry entry in clips)
            {
                if (entry.ClipId == clipId)
                {
                    return entry.Clip;
                }
            }

            return null;
        }
    }
}
