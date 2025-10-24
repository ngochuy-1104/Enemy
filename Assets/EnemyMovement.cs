using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float speed = 2f;
    public float patrolDistance = 10f;
    public Vector2 moveDir = Vector2.left;   // hướng ban đầu sang trái
    public bool flipSprite = true;

    private Vector3 _startPos;
    private Vector3 _targetPos;
    private bool _movingToTarget = true;
    private SpriteRenderer _spriteRenderer;

    void Start()
    {
        _startPos = transform.position;
        _targetPos = _startPos + (Vector3)(moveDir.normalized * patrolDistance);
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        MoveBetweenPoints();
    }

    void MoveBetweenPoints()
    {
        // Tính hướng di chuyển hiện tại
        Vector3 target = _movingToTarget ? _targetPos : _startPos;
        Vector3 dir = (target - transform.position).normalized;

        // Di chuyển mượt mà
        transform.position += dir * speed * Time.deltaTime;

        // Khi đến gần mục tiêu, đảo hướng
        if (Vector3.Distance(transform.position, target) < 0.05f)
        {
            _movingToTarget = !_movingToTarget;

            if (flipSprite && _spriteRenderer != null)
            {
                _spriteRenderer.flipX = !_spriteRenderer.flipX;
            }
        }
    }

    // Vẽ đường đi để dễ nhìn trong Scene View
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Vector3 from = Application.isPlaying ? _startPos : transform.position;
        Vector3 to = from + (Vector3)(moveDir.normalized * patrolDistance);
        Gizmos.DrawLine(from, to);
        Gizmos.DrawSphere(from, 0.1f);
        Gizmos.DrawSphere(to, 0.1f);
    }
}
