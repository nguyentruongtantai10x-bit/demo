using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class MainConTroller : MonoBehaviour
{
    public float speed = 5f;
    private Rigidbody2D rb;
    private Vector2 moveInput;
    private Animator anim;
    private string currentState;

    [Header("CHUYỂN CẢNH")]
    [Tooltip("Viết y hệt tên file Scene trong Build Settings")]
    public string tenSceneChuyenDen = "Combat Processing";
    private bool daChuyenThanhCong = false;
    private bool dangNhanLenh = false;

    // ── Đồng bộ với ChuyenCanh ──────────────────────────
    private static bool coViTriLuu = false;
    private static Vector3 viTriDaLuu;
    // ────────────────────────────────────────────────────

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        daChuyenThanhCong = false;
        dangNhanLenh = false;

        // Nếu có vị trí đã lưu → đặt lại ngay sau 1 frame
        if (coViTriLuu)
        {
            StartCoroutine(DatViTriSauFrame());
        }
    }

    // Chờ 1 frame để Rigidbody2D khởi tạo xong rồi mới teleport
    private IEnumerator DatViTriSauFrame()
    {
        yield return null;

        transform.position = viTriDaLuu;
        if (rb != null) rb.position = viTriDaLuu; // Đồng bộ cả Rigidbody2D
        coViTriLuu = false;

        Debug.Log($"Player về vị trí đã lưu: {viTriDaLuu}");
    }

    void Update()
    {
        // === DI CHUYỂN ===
        if (!dangNhanLenh)
        {
            if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
            { moveInput = Vector2.up; dangNhanLenh = true; }
            else if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow))
            { moveInput = Vector2.down; dangNhanLenh = true; }
            else if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow))
            { moveInput = Vector2.left; dangNhanLenh = true; }
            else if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
            { moveInput = Vector2.right; dangNhanLenh = true; }
        }

        if (!Input.anyKey)
        {
            moveInput = Vector2.zero;
            dangNhanLenh = false;
        }

        rb.linearVelocity = moveInput * speed;
        UpdateAnim();
    }

    // === CHUYỂN CẢNH KHI CHẠM QUÁI ===
    // Trong MainConTroller — chỉ sửa hàm OnCollisionEnter2D
    void OnCollisionEnter2D(Collision2D vaCham)
    {
        if (daChuyenThanhCong || !vaCham.gameObject.CompareTag("Enemy"))
            return;

        daChuyenThanhCong = true;

        // Bảo Enemy đứng yên + lưu ID để xóa sau
        EnemyMove enemy = vaCham.gameObject.GetComponent<EnemyMove>();
        if (enemy != null) enemy.DungLai();

        // Lưu vị trí Player
        viTriDaLuu = transform.position;
        coViTriLuu = true;

        SceneManager.LoadScene(tenSceneChuyenDen);
    }

    // === ANIMATION ===
    void UpdateAnim()
    {
        if (moveInput == Vector2.zero)
        {
            anim.speed = 0;
            return;
        }
        anim.speed = 1;

        if (moveInput.x > 0) PlayAnim("Right");
        else if (moveInput.x < 0) PlayAnim("Left");
        else if (moveInput.y > 0) PlayAnim("Up");
        else if (moveInput.y < 0) PlayAnim("Down");
    }

    void PlayAnim(string newState)
    {
        if (currentState == newState) return;
        currentState = newState;
        anim.Play(newState);
    }
}