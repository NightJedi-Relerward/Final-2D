using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private GameController _gameController;
    [SerializeField] private GameObject _kickLeft;
    [SerializeField] private GameObject _kickRight;

    [SerializeField] private float _speed = 5f;
    [SerializeField] private float _jump = 8f;

    private Rigidbody2D _rb;
    private Animator _animator;
    private SpriteRenderer _spriteRenderer;

    private bool _facingLeft;
    private bool _isGrounded;

    private void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
        _animator = GetComponent<Animator>();
        _spriteRenderer = GetComponent<SpriteRenderer>();

        // 确保它们一开始是隐藏的
        if (_kickLeft != null) _kickLeft.SetActive(false);
        if (_kickRight != null) _kickRight.SetActive(false);
    }

    private void Update()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");

        _rb.linearVelocity = new Vector2(horizontal * _speed, _rb.linearVelocity.y);

        if (horizontal < 0)
        {
            _facingLeft = true;
            _spriteRenderer.flipX = true;
        }
        else if (horizontal > 0)
        {
            _facingLeft = false;
            _spriteRenderer.flipX = false;
        }

        if (_animator != null)
        {
            _animator.SetFloat("Speed", Mathf.Abs(horizontal));
        }

        if (Input.GetKeyDown(KeyCode.W) && _isGrounded)
        {
            _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, _jump);
            _isGrounded = false;
            if (_animator != null) _animator.SetBool("IsJumping", true);
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            Kick();
        }
    }

    private void Kick()
    {
        Debug.Log("SPACE PRESSED");

        _animator?.SetTrigger("Kick");

        if (_facingLeft)
        {
            _kickLeft?.SetActive(true);
        }
        else
        {
            _kickRight?.SetActive(true);
        }

        Invoke(nameof(DisableKickBoxes), 0.1f);
    }

    private void DisableKickBoxes()
    {
        if (_kickLeft != null) _kickLeft.SetActive(false);
        if (_kickRight != null) _kickRight.SetActive(false);
    }


    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            _isGrounded = true;
            if (_animator != null) _animator.SetBool("IsJumping", false);
        }
    }
}