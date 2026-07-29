using UnityEngine;
using UnityEngine.SceneManagement;

public class EnemyMove : MonoBehaviour
{
    public float speed = 2f;
    public float minX, maxX, minY, maxY;
    public LayerMask obstacleLayer;
    public float checkDistance = 0.4f;
    public float detectRadius = 5f;
    public float vongnho = 0.5f;
    public float thoiGianDiToiThieu = 1.2f;
    public float thoiGianDoiHuongMax = 5f;

    [Header("Phát Hiện Kẹt")]
    public float nguongKet = 0.05f;
    public float thoiGianKiemTraKet = 0.3f;

    private Rigidbody2D rb;
    private Vector2 moveDir;
    private Animator anim;
    private MainConTroller player;
    private float currentSpeed;
    private string currentState;
    private float thoiGianHuong;
    private Vector2 lastPosition;
    private float demKiemTraKet;
    private bool dangChuyenScene = false;

    // ── Dùng vị trí spawn làm ID cố định ────────────────
    // Lưu vị trí ban đầu của Enemy khi scene load
    // vì GetInstanceID thay đổi mỗi lần load lại
    public static Vector2 viTriEnemyCanXoa = new Vector2(float.MaxValue, float.MaxValue);
    public static bool coEnemyCanXoa = false;
    private const float nguongNhanDang = 0.1f; // Sai số cho phép khi so sánh vị trí
    private Vector2 viTriSpawn; // Vị trí gốc lúc scene mới load
    // ────────────────────────────────────────────────────

    void Start()
    {
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        currentSpeed = speed;
        player = FindFirstObjectByType<MainConTroller>();
        ChooseDirection();
        ResetThoiGian();
        lastPosition = rb.position;
        demKiemTraKet = thoiGianKiemTraKet;

        // Ghi nhớ vị trí spawn làm ID
        viTriSpawn = rb.position;

        // Nếu đây là Enemy cần xóa → tự hủy ngay
        if (coEnemyCanXoa &&
            Vector2.Distance(viTriSpawn, viTriEnemyCanXoa) < nguongNhanDang)
        {
            coEnemyCanXoa = false;
            viTriEnemyCanXoa = new Vector2(float.MaxValue, float.MaxValue);
            Destroy(gameObject);
            return;
        }
    }

    void Update()
    {
        if (dangChuyenScene)
        {
            rb.linearVelocity = Vector2.zero;
            anim.speed = 0;
            return;
        }

        rb.linearVelocity = moveDir * currentSpeed;
        anim.speed = currentSpeed > 0 ? 1 : 0;

        bool foundPlayer = DetectPlayer();

        if (!foundPlayer)
        {
            demKiemTraKet -= Time.deltaTime;
            if (demKiemTraKet <= 0)
            {
                if (BiKet()) QuayNguoc();
                lastPosition = rb.position;
                demKiemTraKet = thoiGianKiemTraKet;
            }

            thoiGianHuong -= Time.deltaTime;
            if (thoiGianHuong <= 0 || NeedChangeDirection())
            {
                ChooseDirection();
                ResetThoiGian();
            }
        }

        UpdateAnim();
    }

    // Gọi từ MainConTroller khi va chạm
    public void DungLai()
    {
        dangChuyenScene = true;
        rb.linearVelocity = Vector2.zero;
        anim.speed = 0;

        // Lưu vị trí spawn của mình làm dấu nhận dạng
        viTriEnemyCanXoa = viTriSpawn;
        coEnemyCanXoa = true;

        Debug.Log($"Lưu Enemy cần xóa tại vị trí spawn: {viTriSpawn}");
    }

    bool BiKet()
    {
        float quangDuong = Vector2.Distance(rb.position, lastPosition);
        return quangDuong < nguongKet;
    }

    void QuayNguoc()
    {
        moveDir = -moveDir;
        ResetThoiGian();
    }

    void ResetThoiGian()
    {
        thoiGianHuong = Random.Range(thoiGianDiToiThieu, thoiGianDoiHuongMax);
    }

    bool NeedChangeDirection()
    {
        Vector2 nextPos = rb.position + moveDir * checkDistance;
        if (nextPos.x < minX || nextPos.x > maxX ||
            nextPos.y < minY || nextPos.y > maxY)
            return true;

        RaycastHit2D hit = Physics2D.Raycast(
            rb.position, moveDir, checkDistance, obstacleLayer);
        return hit.collider != null;
    }

    void ChooseDirection()
    {
        Vector2 newDir;
        int attempts = 0;
        do
        {
            newDir = Random.Range(0, 4) switch
            {
                0 => Vector2.up,
                1 => Vector2.down,
                2 => Vector2.left,
                _ => Vector2.right
            };
            attempts++;
        }
        while (newDir == moveDir && attempts < 10);

        moveDir = newDir;
    }

    bool DetectPlayer()
    {
        if (player == null) player = FindFirstObjectByType<MainConTroller>();
        if (player == null) { currentSpeed = speed; return false; }

        float distance = Vector2.Distance(transform.position, player.transform.position);

        if (distance > detectRadius) { currentSpeed = speed; return false; }
        if (distance <= vongnho) { currentSpeed = 0; return true; }

        currentSpeed = speed;
        Vector2 dir = (player.transform.position - transform.position).normalized;

        float absX = Mathf.Abs(dir.x);
        float absY = Mathf.Abs(dir.y);
        const float doLech = 0.25f;

        if (absX > absY + doLech)
            moveDir = dir.x > 0 ? Vector2.right : Vector2.left;
        else if (absY > absX + doLech)
            moveDir = dir.y > 0 ? Vector2.up : Vector2.down;

        return true;
    }

    void UpdateAnim()
    {
        if (currentSpeed <= 0) return;
        if (moveDir == Vector2.up) PlayAnim("up");
        else if (moveDir == Vector2.down) PlayAnim("down");
        else if (moveDir == Vector2.left) PlayAnim("left");
        else if (moveDir == Vector2.right) PlayAnim("right");
    }

    void PlayAnim(string state)
    {
        if (currentState == state) return;
        currentState = state;
        anim.Play(state);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectRadius);
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, vongnho);
    }
}