using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SmackLevelUpgrade : UpgradeBase
{
    public LevelBase upgrade;

    private void Start() {
        UpdateUI();
    }

    public override void LockUpgrade() {
        isUnlocked = false;
    }

    public override void UnlockUpgrade() {
        isUnlocked = true;
    }

    public override void Upgrade() {
        if (!isUnlocked) {
            return;
        }

        if (currentUpgrade >= maxUpgrade) {
            LockUpgrade();
            // Upgrade is maxed out, lock that shit down ASAP
            return;
        }

        if (!SkillTreeManager.instance.SpendSkillPoints(upgradeCost)) {
            // make fun of them for being a broke ass bitch or sm shi
            return;
        }

       
        currentUpgrade++;
        upgrade.Upgrade();
        UpdateUI();
    }
}
