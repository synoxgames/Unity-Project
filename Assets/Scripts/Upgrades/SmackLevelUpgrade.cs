using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SmackLevelUpgrade : UpgradeBase
{
    public UpgradeType upgradeType;
    public LevelBase upgrade;

    private void Start() {
        UpdateUI();
    }

    public override void Upgrade() {
        if (!CanPurchase) return;
        if (!SkillTreeManager.instance.SpendSkillPoints(upgradeCost)) return;

        currentUpgrade++;
        upgrade.Upgrade(upgradeType);

        SkillTreeManager.instance.RefreshAllNodes();   // re-checks every node's requirements
    }
}
