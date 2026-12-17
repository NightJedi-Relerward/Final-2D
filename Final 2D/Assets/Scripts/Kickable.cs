using UnityEngine;

public enum Rarity
{
    Common,
    Uncommon,
    Rare
}

public class Kickable : MonoBehaviour
{
    [SerializeField] private Rigidbody2D _rigidbody;
    [SerializeField] private GameObject _explosionVfxPrefab;
    [SerializeField] private AudioClip _explosionSfx;

    public Rarity rarity;
    public int points;
    public string itemName;

    private bool _wasKicked;
    private GameController _gameController;

    private void Start()
    {
        _gameController = GameObject.FindAnyObjectByType<GameController>();
        if (_rigidbody == null) _rigidbody = GetComponent<Rigidbody2D>();
    }

    public void Kick(Vector3 force)
    {
        if (_wasKicked) return;
        _wasKicked = true;

        if (_rigidbody != null)
        {
            _rigidbody.AddForce(force, ForceMode2D.Impulse);
        }

        if (_gameController != null)
        {
            _gameController.Kicked(gameObject, rarity);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!_wasKicked) return;
        if (!collision.gameObject.CompareTag("Player"))
        {
            Explode();
        }
    }

    private void Explode()
    {
        if (_explosionVfxPrefab != null)
        {
            Instantiate(_explosionVfxPrefab, transform.position, Quaternion.identity);
        }

        if (_explosionSfx != null && Camera.main != null)
        {
            AudioSource.PlayClipAtPoint(_explosionSfx, Camera.main.transform.position);
        }

        if (_gameController != null)
        {
            _gameController.RemoveItemFromList(gameObject);
        }

        Destroy(gameObject);
    }
}