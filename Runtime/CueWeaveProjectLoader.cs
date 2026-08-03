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
        private AudioSource audioSource = null;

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
                    PlayClip(action.clipId);
                    break;

                default:
                    Debug.LogWarning(
                        $"Unsupported CueWeave action: {action.type}",
                        this
                    );
                    break;
            }
        }

        private void PlayClip(string clipId)
        {
            if (audioSource == null)
            {
                Debug.LogError(
                    "CueWeave AudioSource is not assigned.",
                    this
                );

                return;
            }

            AudioClip clip = FindClip(clipId);

            if (clip == null)
            {
                Debug.LogWarning(
                    $"CueWeave clip was not found: {clipId}",
                    this
                );

                return;
            }

            audioSource.PlayOneShot(clip);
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