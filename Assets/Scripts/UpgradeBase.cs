using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

[System.Serializable]
public class UpgradeRequirement {
    public UpgradeBase upgrade;
    public int requiredLevel = 1;
}

public abstract class UpgradeBase : MonoBehaviour
{
    public string upgradeName;
    public int upgradeCost = 1;

    public int maxUpgrade = 3;
    public int currentUpgrade = 0;

    public List<UpgradeRequirement> requirements;
    public bool isUnlocked;

    public TextMeshProUGUI upgradeText;
    public TextMeshProUGUI amountText;
    public Button upgradeButton;

    public bool IsMaxed => currentUpgrade >= maxUpgrade;

    public bool RequirementsMet {
        get {
            foreach (var r in requirements) {
                if (r.upgrade == null) continue;
                if (r.upgrade.currentUpgrade < r.requiredLevel) return false;
            }
            return true;
        }
    }

    public bool CanPurchase =>
       RequirementsMet && !IsMaxed && SkillTreeManager.instance.CanAfford(upgradeCost);

    public abstract void Upgrade();

    protected virtual void Awake() {
        upgradeButton.onClick.AddListener(Upgrade);
    }

    public void UpdateUI() {
        bool unlocked = RequirementsMet;
        gameObject.SetActive(unlocked);   // invisible until requirements are met
        if (!unlocked) return;

        upgradeButton.interactable = CanPurchase;
        upgradeText.text = upgradeName;
        amountText.text = IsMaxed ? $"{currentUpgrade}/{maxUpgrade} | MAX"
            : $"{currentUpgrade}/{maxUpgrade} | {upgradeCost}SP";
    }

    private void OnEnable() {
        if (SkillTreeManager.instance != null) UpdateUI();
    }
}
