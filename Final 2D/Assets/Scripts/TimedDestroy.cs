using UnityEngine;

public class TimedDestroy : MonoBehaviour
{
    [SerializeField] private float _lifetime = 1f; // 默认1秒后销毁

    private void Start()
    {
        // 物体生成1秒后自动销毁
        Destroy(gameObject, _lifetime);
    }
}