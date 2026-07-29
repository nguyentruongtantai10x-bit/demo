using UnityEngine;

public class EnemyMove : MonoBehaviour
{
    public float speed = 2f;
    public float minX;
    public float maxX;
    public float minY;
    public float maxY;
    public LayerMask obstacleLayer;
    public float checkDistance = 0.4f;
    public float detectRadius = 5f;
    public float vongnho = 0.5f;
    public float thoiGianDiToiThieu = 1.2f;

    private Rigidbody2D rb;
    private Vector2 moveDir;
    private Animator anim;
    private MainConTroller player;
    private float currentSpeed;
    private string currentState;
    private float thoiGianHuong;

    void Start()
    {
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        currentSpeed = speed;
        player = FindFirstObjectByType<MainConTroller>();
        ChooseDirection();
        thoiGianHuong = thoiGianDiToiThieu;
    }

    void Update()
    {
        bool foundPlayer = DetectPlayer();

        anim.speed = currentSpeed > 0 ? 1 : 0;

        if (!foundPlayer)
        {
            thoiGianHuong -= Time.deltaTime;
            if (thoiGianHuong <= 0 && NeedChangeDirection())
            {
                ChooseDirection();
                thoiGianHuong = thoiGianDiToiThieu;
            }
        }

        UpdateAnim();
    }

    void FixedUpdate()
    {
        // Đã sửa tương thích mọi bản Unity
        rb.linearVelocity = moveDir * currentSpeed;
    }

    bool NeedChangeDirection()
    {
        Vector2 nextPos = rb.position + moveDir * checkDistance;

        if (nextPos.x < minX || nextPos.x > maxX ||
            nextPos.y < minY || nextPos.y > maxY)
        {
            return true;
        }

        RaycastHit2D hit = Physics2D.Raycast(
            rb.position,
            moveDir,
            checkDistance,
            obstacleLayer);

        return hit.collider != null;
    }

    void ChooseDirection()
    {
        switch (Random.Range(0, 4))
        {
            case 0: moveDir = Vector2.up; break;
            case 1: moveDir = Vector2.down; break;
            case 2: moveDir = Vector2.left; break;
            case 3: moveDir = Vector2.right; break;
        }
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

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectRadius);
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, vongnho);
    }
}