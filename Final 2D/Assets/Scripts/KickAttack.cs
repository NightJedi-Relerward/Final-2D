using UnityEngine;

public class KickAttack : MonoBehaviour
{
    [SerializeField] public float _lifetime = 0.1f;
    [SerializeField] private Vector3 _kickAmount = new Vector3(5f, 5f, 0f); 

    private float _timer;

    private void Start()
    {
        Debug.Log("KickAttack Start");
    }

    private void OnEnable()
    {
        Debug.Log(gameObject.name + " ENABLED");

        _timer = _lifetime;
    }

    private void Update()
    {
        _timer -= Time.deltaTime;
        if (_timer <= 0f)
        {
            gameObject.SetActive(false);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("触发框碰到了: " + collision.gameObject.name);
        if (collision.gameObject.TryGetComponent<Kickable>(out Kickable kickable))
        {
            kickable.Kick(_kickAmount);
        }
    }
}