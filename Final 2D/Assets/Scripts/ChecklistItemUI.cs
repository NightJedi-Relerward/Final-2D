using UnityEngine;

public class ChecklistItemUI : MonoBehaviour
{
    public GameObject _checkIcon;
    public GameObject _requiredItem;

    private bool _isFound = false;

    private void Start()
    {
        if (_checkIcon != null)
        {
            _checkIcon.SetActive(false);
        }
    }

    private void Update()
    {
        // 同时兼容 Destroy 销毁 (== null) 和 SetActive 隐藏 (!activeInHierarchy)
        if (!_isFound && (_requiredItem == null || !_requiredItem.activeInHierarchy))
        {
            FoundItem();
        }
    }

    public void SetItem(GameObject itemObject)
    {
        _requiredItem = itemObject;
    }

    public void FoundItem()
    {
        if (_isFound) return;
        _isFound = true;

        if (_checkIcon != null)
        {
            _checkIcon.SetActive(true);
        }
    }
}