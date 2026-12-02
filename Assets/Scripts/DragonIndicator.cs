using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DragonIndicator : MonoBehaviour
{
    [Header("Options")]
    public float smoothSpeed = 0f;

    Transform player;
    Transform dragon;
    RectTransform rect;
    float currentAngle;

    void Awake() {
        rect = GetComponent<RectTransform>();
        player = GameObject.FindWithTag("Player").transform;
        dragon = GameObject.FindWithTag("Dragon").transform;
    }

    void Update() {
        if (dragon == null || player == null) {
            gameObject.SetActive(false);
            return;
        }

        Vector3 toTarget = dragon.position - player.position;
        toTarget.y = 0f;

        // standing on target, angle undefined
        if (toTarget.sqrMagnitude < 0.0001f) return;

        Vector3 forward = player.forward;
        forward.y = 0f;

        float angle = Vector3.SignedAngle(forward, toTarget, Vector3.up);

        float uiAngle = -angle;

        currentAngle = smoothSpeed > 0f ? Mathf.LerpAngle(currentAngle, uiAngle, smoothSpeed * Time.deltaTime) : uiAngle;

        rect.localRotation = Quaternion.Euler(0f, 0f, currentAngle);
    }
}
