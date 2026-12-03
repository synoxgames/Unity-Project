using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class SkillTreeManager : MonoBehaviour
{
    public GameObject skillTreeScreen;
    public int skillPoints = 0;
    public bool inSkillTree = false;

    public TextMeshProUGUI skillPointText;

    public static SkillTreeManager instance;


    private void Awake() {
        if (instance != this && instance != null) {
            print("WOAH! WE ACTUALLY GOT THIS");
            Destroy(instance);
        }

        instance = this;
    }

    private void Update() {
        if (Input.GetKeyDown(KeyCode.X)) {
            if (!inSkillTree) {
                OpenSkillTree();
            } else {
                CloseSkillTree();
            }
        }
    }

    public void OpenSkillTree() {
        inSkillTree = true;

        skillTreeScreen.SetActive(true);
        UpdateUI();
        RefreshAllNodes();
        PauseManager.instance.PauseGame();
    }

    public void CloseSkillTree() {
        inSkillTree = false;

        skillTreeScreen.SetActive(false);
        PauseManager.instance.ResumeGame();
    }

    public void AddSkillPoint(int sp) {
        skillPoints += sp;

        if (skillTreeScreen.activeSelf) {
            UpdateUI();
            RefreshAllNodes();
        }
    }

    public bool SpendSkillPoints(int cost) {
        if (cost > skillPoints) return false;

        skillPoints -= cost;
        UpdateUI();
        return true;
    }

    public void UpdateUI() {
        skillPointText.text = $"{GetCurrentSP()} SP";
    }

    public int GetCurrentSP() {
        return skillPoints;
    }

    public bool CanAfford(int cost) {
        return skillPoints >= cost;
    }
    public void RefreshAllNodes() {
        foreach (var n in skillTreeScreen.GetComponentsInChildren<UpgradeBase>(true))
            n.UpdateUI();
    }



}
