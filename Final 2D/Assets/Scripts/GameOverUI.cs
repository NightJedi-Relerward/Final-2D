using TMPro;
using UnityEngine;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] private GameController _gameController;
    [SerializeField] private TextMeshProUGUI _commonPointsText;
    [SerializeField] private TextMeshProUGUI _uncommonPointsText;
    [SerializeField] private TextMeshProUGUI _rarePointsText;
    [SerializeField] private TextMeshProUGUI _finalPointsText;

    private string _itemString = "Final score: ";

    public void Activate(int commonPoints, int uncommonPoints, int rarePoints, int finalPoints)
    {
        gameObject.SetActive(true);

        if (_commonPointsText != null) _commonPointsText.text = "Common: " + commonPoints;
        if (_uncommonPointsText != null) _uncommonPointsText.text = "Uncommon: " + uncommonPoints;
        if (_rarePointsText != null) _rarePointsText.text = "Rare: " + rarePoints;
        if (_finalPointsText != null) _finalPointsText.text = _itemString + finalPoints;
    }

    public void RestartButton()
    {
        _gameController.RestartGame();
    }
}