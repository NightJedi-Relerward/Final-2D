using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class HUD : MonoBehaviour
{
    [SerializeField] private Transform _checklistParent;
    [SerializeField] private ChecklistItemUI _checklistItemPrefab;
    [SerializeField] private TextMeshProUGUI _commonPointsText;
    [SerializeField] private TextMeshProUGUI _uncommonPointsText;
    [SerializeField] private TextMeshProUGUI _rarePointsText;
    [SerializeField] private TextMeshProUGUI _timerText;

    private List<ChecklistItemUI> _checklistItems = new List<ChecklistItemUI>();
    public void ResetPointsPlaceholder()
    {
        if (_commonPointsText != null) _commonPointsText.text = "Common: ##";
        if (_uncommonPointsText != null) _uncommonPointsText.text = "Uncommon: ##";
        if (_rarePointsText != null) _rarePointsText.text = "Rare: ##";
    }
    public void SetRequiredItems(List<GameObject> items)
    {
        foreach (Transform child in _checklistParent)
        {
            Destroy(child.gameObject);
        }
        _checklistItems.Clear();

        foreach (GameObject item in items)
        {
            ChecklistItemUI newItemUI = Instantiate(_checklistItemPrefab, _checklistParent);
            newItemUI.SetItem(item);
            _checklistItems.Add(newItemUI);
        }
    }

    public void KickedItem(GameObject item)
    {
        foreach (ChecklistItemUI uiItem in _checklistItems)
        {
            if (uiItem._requiredItem == item)
            {
                uiItem.FoundItem();
                break;
            }
        }
    }

    public void UpdatePointsText(int commonPoints, int uncommonPoints, int rarePoints)
    {
        if (_commonPointsText != null) _commonPointsText.text = "Common: " + commonPoints;
        if (_uncommonPointsText != null) _uncommonPointsText.text = "Uncommon: " + uncommonPoints;
        if (_rarePointsText != null) _rarePointsText.text = "Rare: " + rarePoints;
    }

    public void UpdateTimerText(float timeLeft)
    {
        if (_timerText != null)
        {
            _timerText.text = timeLeft.ToString("F4");
        }
    }
}