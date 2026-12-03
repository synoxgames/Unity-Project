using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UpgradeNodeLine : MonoBehaviour
{
    public Image linePrefab;
    public float thickness = 6f;
    public float padding = 60f;
    public Color availableColor = new Color(1f, 1f, 1f, 0.3f);   // node visible, not bought yet
    public Color ownedColor = new Color(1f, 1f, 1f, 1f);     // node has at least 1 level

    private UpgradeBase node;
    private readonly List<Image> lines = new List<Image>();
    private bool built;

    private void Awake() {
        node = GetComponent<UpgradeBase>();
    }

    private void OnEnable() {
        if (!built) BuildLines();
        foreach (var l in lines) if (l) l.gameObject.SetActive(true);
    }

    private void OnDisable() {
        foreach (var l in lines) if (l) l.gameObject.SetActive(false);
    }

    private void Update() {
        Color c = node.currentUpgrade > 0 ? ownedColor : availableColor;
        foreach (var l in lines) l.color = c;
    }

    private void BuildLines() {
        built = true;
        Vector2 b = ((RectTransform)transform).anchoredPosition;

        foreach (var r in node.requirements) {
            if (r.upgrade == null) continue;

            Vector2 a = ((RectTransform)r.upgrade.transform).anchoredPosition;

            float distance = Vector2.Distance(a, b);
            float length = distance - padding * 2f;
            if (length <= 0f) continue;                  // nodes too close for a line

            Vector2 dir = (b - a) / distance;
            Vector2 start = a + dir * padding;
            Vector2 end = b - dir * padding;

            var line = Instantiate(linePrefab, transform.parent);
            line.raycastTarget = false;
            line.transform.SetAsFirstSibling();

            var rt = (RectTransform)line.transform;
            rt.anchoredPosition = (start + end) / 2f;
            rt.sizeDelta = new Vector2(length, thickness);
            rt.localRotation = Quaternion.Euler(0, 0, Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg);

            lines.Add(line);
        }
    }
}
