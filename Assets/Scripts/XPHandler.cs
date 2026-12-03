using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class XPHandler : MonoBehaviour
{
    [Header("XP Floats")]
    public float currentXP = 0f;
    public int currentLevel = 1;
    private float nextLevelXP = 5f;
    private const float LEVEL_MULTIPLIER = 1.25f;

    [Header("UI")]
    public Slider xpSlider;
    public TextMeshProUGUI levelText;
    public TextMeshProUGUI levelNameText;
    public TextMeshProUGUI xpText;

    [Header("Other")]
    public GameObject levelUpText;
    public AudioClip levelUpAudio;
    private AudioSource audioSource;

    public static XPHandler instance;
    bool isLevellingUp = false;

    private void Awake() {
        if (instance != this) Destroy(instance);
        instance = this;
    }

    private void Start() {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();
        nextLevelXP = 5f;
        UpdateSlider();
    }

    public void AddXP(float amount) {
        currentXP += amount;
        while (currentXP >= nextLevelXP) {
            currentXP -= nextLevelXP; 
            LevelUp();

            if (!isLevellingUp) StartCoroutine(LevelUpUI());
        }

        UpdateSlider();
    }

    public void LevelUp() {
        currentLevel++;
        nextLevelXP = Mathf.Pow(currentLevel, LEVEL_MULTIPLIER) + 5f;
        SkillTreeManager.instance.AddSkillPoint(1);
        LevelManager.instance.UpdateMoney(30);
        UpdateSlider();
    }

    public IEnumerator LevelUpUI() {
        isLevellingUp = true;
        audioSource.PlayOneShot(levelUpAudio);
        levelUpText.SetActive(true);
        yield return new WaitForSeconds(6.648f);
        levelUpText.SetActive(false);
        isLevellingUp = false;
    }

    public void UpdateSlider() {
        xpSlider.maxValue = nextLevelXP;
        xpSlider.value = currentXP;
        UpdateUI();
    }

    public void UpdateUI() {
        levelText.text = $"Level {currentLevel}";
        levelNameText.text = GetNameFromLevel(currentLevel);
        xpText.text = $"{currentXP:0.000} / {nextLevelXP:0.00} xp";

    }

    public string GetNameFromLevel(int level) {
        string name = "Participating Member of Society";

        switch (level) {
            case 0:
                return "Participating Member of Society";
            case 1:
                return "Unproductive Member of Society";
            case 2:
                return "Member of Society";
            case 3:
                return "Disappointing Member of Society";
            case 4:
                return "Burdenous Member of Society";
            case 5:
                return "Questionable Member of Society";
            case 6:
                return "Scary Member of Society";
            case 7:
                return "Threatening Member of Society";
            case 8:
                return "Rejected Member of Society";
            case 9:
                return "Enemy of the Block";
            case 10:
                return "Enemy of the Neighbourhood";
            case 11:
                return "Enemy of the Town";
            case 12: 
                return "Enemy of the City";
            case 13: 
                return "Enemy of the County";
            case 14: 
                return "Enemy of the State";
            case 15: 
                return "Enemy of the Country";
            case 16: 
                return "Enemy of the Continent";
            case 17: 
                return "Enemy of the Hemisphere";
            case 18: 
                return "Enemy of the Planet";
            case 19: 
                return "Enemy of the Solar System";
            case 20: 
                return "Enemy of the Galaxy";
            case 21: 
                return "Enemy of the Local Group";
            case 22: 
                return "Enemy of the Universe";
            case 23: 
                return "Enemy of Reality Itself";
            case 24: 
                return "Enemy of the Concept of Existence";
            case 25: 
                return "Cosmic Disappointment";

                // ... Make more n shi

            case 26:
                return "The Second Coming of Christ";
            case 27:
                return "Homeless Heroin Addict";

            default:
                return name;
        }
    }
}
