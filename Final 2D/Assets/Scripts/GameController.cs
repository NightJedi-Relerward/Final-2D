using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameController : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private HUD _hud;
    [SerializeField] private StartGameUI _startGameUI;
    [SerializeField] private GameOverUI _gameOverUI;

    [Header("UI Checklist")]
    [SerializeField] private ChecklistItemUI _aquariumCheckUI;
    [SerializeField] private ChecklistItemUI _globeCheckUI;
    [SerializeField] private ChecklistItemUI _computerCheckUI;

    [Header("Player & Environment")]
    [SerializeField] private Player _player;
    [SerializeField] private float _maxTimeSeconds = 60f;

    [Header("Item Spawning")]
    [SerializeField] private GameObject[] _itemPrefabs;
    [SerializeField] private Transform[] _spawnAreas;
    [SerializeField] private float _spawnInterval = 2f;

    private List<GameObject> _allSpawnedItems = new List<GameObject>();

    private int _commonPoints;
    private int _uncommonPoints;
    private int _rarePoints;
    private float _timeRemaining;
    private float _spawnTimer;
    private bool _runGame;

    private void Start()
    {
        SetGameEnabled(false);

        _commonPoints = 0;
        _uncommonPoints = 0;
        _rarePoints = 0;
        _timeRemaining = _maxTimeSeconds;

        if (_hud != null)
        {
            _hud.ResetPointsPlaceholder();
            _hud.UpdateTimerText(_timeRemaining);
        }

        if (_gameOverUI != null) _gameOverUI.gameObject.SetActive(false);
        if (_startGameUI != null) _startGameUI.gameObject.SetActive(true);
    }

    private void Update()
    {
        if (_runGame)
        {
            _timeRemaining -= Time.deltaTime;

            if (_timeRemaining <= 0)
            {
                _timeRemaining = 0;
                if (_hud != null) _hud.UpdateTimerText(_timeRemaining);
                EndGame();
                return;
            }

            if (_hud != null) _hud.UpdateTimerText(_timeRemaining);

            _spawnTimer += Time.deltaTime;
            if (_spawnTimer >= _spawnInterval)
            {
                _spawnTimer = 0f;
                SpawnRandomItem();
            }
        }
    }

    public void StartGame()
    {
        if (_startGameUI != null) _startGameUI.gameObject.SetActive(false);
        if (_gameOverUI != null) _gameOverUI.gameObject.SetActive(false);
        SetGameEnabled(true);

        _commonPoints = 0;
        _uncommonPoints = 0;
        _rarePoints = 0;
        _timeRemaining = _maxTimeSeconds;
        _spawnTimer = 0f;

        foreach (GameObject item in _allSpawnedItems)
        {
            if (item != null) Destroy(item);
        }
        _allSpawnedItems.Clear();

        if (_hud != null)
        {
            _hud.UpdatePointsText(_commonPoints, _uncommonPoints, _rarePoints);
            _hud.UpdateTimerText(_timeRemaining);
        }
    }

    private void SpawnRandomItem()
    {
        if (_itemPrefabs == null || _itemPrefabs.Length == 0 || _spawnAreas == null || _spawnAreas.Length == 0) return;

        int randomItemIndex = Random.Range(0, _itemPrefabs.Length);
        int randomSpawnIndex = Random.Range(0, _spawnAreas.Length);

        Transform chosenSpawnPoint = _spawnAreas[randomSpawnIndex];
        if (chosenSpawnPoint == null) return;

        GameObject newItem = Instantiate(_itemPrefabs[randomItemIndex], chosenSpawnPoint.position, Quaternion.identity);

        _allSpawnedItems.Add(newItem);
    }

    public void RemoveItemFromList(GameObject item)
    {
        if (_allSpawnedItems != null && _allSpawnedItems.Contains(item))
        {
            _allSpawnedItems.Remove(item);
        }

        string itemName = item.name.ToLower();

        if (itemName.Contains("aquarium") && _aquariumCheckUI != null)
        {
            _aquariumCheckUI.FoundItem();
        }
        else if (itemName.Contains("globe") && _globeCheckUI != null)
        {
            _globeCheckUI.FoundItem();
        }
        else if (itemName.Contains("computer") && _computerCheckUI != null)
        {
            _computerCheckUI.FoundItem();
        }
    }

    public void Kicked(GameObject kickedObject, Rarity rarity)
    {
        switch (rarity)
        {
            case Rarity.Common:
                _commonPoints += 1;
                break;
            case Rarity.Uncommon:
                _uncommonPoints += 2;
                break;
            case Rarity.Rare:
                _rarePoints += 3;
                break;
        }

        if (kickedObject != null && _hud != null)
        {
            _hud.KickedItem(kickedObject);
        }

        if (_hud != null)
        {
            _hud.UpdatePointsText(_commonPoints, _uncommonPoints, _rarePoints);
        }
    }

    private void EndGame()
    {
        SetGameEnabled(false);

        int totalPoints = _commonPoints + _uncommonPoints + _rarePoints;

        if (_gameOverUI != null)
        {
            _gameOverUI.Activate(_commonPoints, _uncommonPoints, _rarePoints, totalPoints);
        }
    }

    private void SetGameEnabled(bool enabled)
    {
        if (_player != null) _player.enabled = enabled;
        _runGame = enabled;
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}