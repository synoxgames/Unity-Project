using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Audio;

public class PauseManager : MonoBehaviour
{
    public List<IEPausable> allPausableItems = new List<IEPausable>();
    public bool isGamePaused = false;
    public AudioMixerGroup pausableAudio;
    public float fadeTime = 1.25f;
    public float pitchMax = 1f;
    public float pitchMin = 0.1f;
    float pitch = 1f;

    public static PauseManager instance;

    private void Awake() {
        if (instance != this && instance != null) {
            Destroy(instance);
        }

        instance = this;
    }

    private void Start() {
        PopulateList();
        ResumeGame(); // Make sure no lingering paused shite
        pitch = pitchMax;
    }

    private void Update() {
        if (isGamePaused && !pitch.Equals(pitchMin)) {
            pitch -= fadeTime * Time.deltaTime;
            if (pitch <= pitchMin) {
                pitch = pitchMin;
            }
        } else if (!isGamePaused && !pitch.Equals(pitchMax)) {
            pitch += fadeTime * Time.deltaTime;
            if (pitch >= pitchMax) {
                pitch = pitchMax;
            }
        }

        pausableAudio.audioMixer.SetFloat("Pitch", pitch);
    }

    public void PopulateList() {
        if (allPausableItems.Count > 0) allPausableItems.Clear();
        allPausableItems.AddRange(FindInterfaces<IEPausable>(true));
    }

    public void PauseGame() {
        foreach (IEPausable pausable in allPausableItems) {
            pausable.OnPause();
        }

        isGamePaused = true;
    }

    public void ResumeGame() {
        foreach (IEPausable pausable in allPausableItems) {
            pausable.OnResume();
        }


        isGamePaused = false;
    }

    public static List<T> FindInterfaces<T>(bool includeInactive = false) where T : class {
        FindObjectsInactive inactiveMode = includeInactive
            ? FindObjectsInactive.Include
            : FindObjectsInactive.Exclude;

        return FindObjectsByType<MonoBehaviour>(inactiveMode, FindObjectsSortMode.None)
            .OfType<T>()
            .ToList();
    }
}
