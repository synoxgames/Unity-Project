using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DragonBob : MonoBehaviour, IEPausable
{
    public float amplitude = 3f;
    public float frequency = 3f;
    bool isPaused = false;
    float pauseOffset = 0.0f;
    
    public void Update() {
        if (isPaused) {
            pauseOffset += Time.deltaTime;
            return;
        }
        transform.localPosition = new Vector3(0, Mathf.Sin((Time.time - pauseOffset) * frequency) * amplitude, 0);
    }

    public void OnPause() {
        isPaused = true;
    }

    public void OnResume() {
        isPaused = false;
    }
}
