using UnityEngine;
 
[RequireComponent(typeof(EnemyAI))]
[RequireComponent(typeof(Rigidbody2D))]
public class EnemyMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 2f;
 
    [SerializeField] private PathWalkability pathWalkability;
 
    // Hướng di chuyển THỰC SỰ trong frame này (zero nếu đứng yên hoặc bị chặn).
    // Có thể dùng để điều khiển Animator giống Player.
    private Vector2 actualMovement;
 
    private Rigidbody2D rb;
    private EnemyAI enemyAI;
    private float knockbackEndTime;
 
    // True nếu Enemy muốn di chuyển nhưng bị chặn bởi ranh giới Path.
    public bool IsBlocked { get; private set; }
    public Vector2 ActualMovement => actualMovement;
 
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        enemyAI = GetComponent<EnemyAI>();
 
        // Enemy thường là Prefab nên không kéo MapManager vào Prefab asset được.
        // Nếu chưa gán trong Inspector thì tự tìm trong Scene.
        if (pathWalkability == null)
        {
            pathWalkability = FindFirstObjectByType<PathWalkability>();
            // Nếu Unity báo lỗi dòng trên, dùng: FindObjectOfType<PathWalkability>();
        }
    }
 
    private void FixedUpdate()
    {
        actualMovement = Vector2.zero;
        IsBlocked = false;
 
        if (Time.time < knockbackEndTime) return;
 
        // Chỉ di chuyển khi đang ở trạng thái Chase HOẶC Patrol
        if (!enemyAI.IsChasing && !enemyAI.IsPatrolling) return;
 
        if (pathWalkability == null)
        {
            Debug.LogWarning($"{name}: chưa có PathWalkability (MapManager) trong Scene.");
            return;
        }
 
        Vector2 targetPosition = Vector2.zero;
 
        // Xác định mục tiêu tùy thuộc vào trạng thái hiện tại của AI
        if (enemyAI.IsChasing)
        {
            Transform player = enemyAI.Player;
            if (player == null) return;
            targetPosition = player.position;
        }
        else if (enemyAI.IsPatrolling)
        {
            targetPosition = enemyAI.CurrentPatrolTarget;
        }
 
        Vector2 current = rb.position;
        Vector2 direction = (targetPosition - current).normalized;
        Vector2 delta = direction * moveSpeed * Time.fixedDeltaTime;
 
        if (TryMove(current, delta))
        {
            actualMovement = direction;
        }
        else
        {
            IsBlocked = true;
        }
    }
 
    // Thử đi thẳng; nếu bị chặn thì thử trượt theo từng trục (giúp qua góc cua).
    // Trả về true nếu Enemy thực sự di chuyển.
    private bool TryMove(Vector2 current, Vector2 delta)
    {
        Vector2 fullMove = current + delta;
        if (pathWalkability.CanMoveTo(fullMove))
        {
            rb.MovePosition(fullMove);
            return true;
        }
 
        // Bỏ qua các thành phần quá nhỏ để Enemy không "nhúc nhích" vô nghĩa
        float minSlide = moveSpeed * Time.fixedDeltaTime * 0.3f;
 
        if (Mathf.Abs(delta.x) > minSlide)
        {
            Vector2 slideX = current + new Vector2(delta.x, 0f);
            if (pathWalkability.CanMoveTo(slideX))
            {
                rb.MovePosition(slideX);
                return true;
            }
        }
 
        if (Mathf.Abs(delta.y) > minSlide)
        {
            Vector2 slideY = current + new Vector2(0f, delta.y);
            if (pathWalkability.CanMoveTo(slideY))
            {
                rb.MovePosition(slideY);
                return true;
            }
        }
 
        return false;
    }
 
    public void ApplyKnockbackDelay(float duration)
    {
        knockbackEndTime = Time.time + duration;
    }
}