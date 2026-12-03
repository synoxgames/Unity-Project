using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SmackLevelManager : LevelBase
{
    [Header("Smack Level Settings")]
    public float injectionIncrease = 10f;
    public float smackDecreaseRate = 1f;

    [Header("UI - Smack Slider")]
    public Slider smackSlider;
    public Gradient smackColourGradient;
    public Gradient textColourGradient;
    public Image smackFillSprite;
    public Text smackText;

    [Header("UI - Smack Plunger")]
    public Transform plunger;
    public Vector3 startPosition;
    public Vector3 endPosition;

    [Header("UI Elements - Warnings")]
    public WarningHandler smackWarningHandler;
    public float withdrawlWarnThreshold = 0.1f;
    public float overdoseWarnThreshold = 0.7f;
    public float smackBlinkSpeed = 0.33f;

    [Header("Withdrawl Elements")]
    public float hallucinationThreshold = 0.25f;
    public GameObject hallucinationsHolder;

    public static SmackLevelManager instance;

    private void Awake() {
        if (instance != this) Destroy(instance);
        instance = this;
    }

    // Start is called before the first frame update
    void Start()
    {
        currentLevel = levelMax / 2f;
        smackSlider.maxValue = levelMax;
        smackSlider.value = currentLevel;
    }

    // Update is called once per frame
    void Update()
    {
        if (isPaused) return;

        DecreaseLevel(smackDecreaseRate * Time.deltaTime);

        UpdateUI();

        if (LevelPercent() <= hallucinationThreshold) {
            if (!hallucinationsHolder.activeSelf) hallucinationsHolder.SetActive(true);
        } else if (hallucinationsHolder.activeSelf) hallucinationsHolder.SetActive(false);
    }

    public override void LevelMaxedOut() {
        print("Overdose");
    }

    public override void LevelReachedZero() {
        ArmManager.instance.KYS();
    }

    public void UpdateUI() {
        // Slider
        smackSlider.maxValue = levelMax;
        smackSlider.value = currentLevel;
        smackFillSprite.color = smackColourGradient.Evaluate(1f - LevelPercent());
        plunger.localPosition = Vector3.Lerp(endPosition, startPosition, LevelPercent());

        smackText.text = $"{(LevelPercent() * 100f):0.0}";
        smackText.color = textColourGradient.Evaluate(1f - LevelPercent());

        // Warning
        if ((currentLevel / levelMax) <= withdrawlWarnThreshold) {
            smackWarningHandler.StartWarning("HEROIN REQUIRED ASAP", smackBlinkSpeed);
        } else if ((currentLevel / levelMax) >= overdoseWarnThreshold) {
            smackWarningHandler.StartWarning("NEARING OVERDOSE!", smackBlinkSpeed);
        } else smackWarningHandler.StopWarning();
    }

    public override void Upgrade(UpgradeType type) {
        switch (type) {
            case UpgradeType.DecreaseDecay:
                smackDecreaseRate /= 1.05f;
                break;
            case UpgradeType.IncreasePotency:
                injectionIncrease *= 1.25f;
                break;
        }
        
    }
}
