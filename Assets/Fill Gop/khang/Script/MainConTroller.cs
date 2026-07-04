using UnityEngine;
using UnityEngine.SceneManagement;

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

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        daChuyenThanhCong = false;
        dangNhanLenh = false;
    }

    void Update()
    {
        // === DI CHUYỂN KHÔNG ĐÈ LỆNH ===
        if (!dangNhanLenh)
        {
            if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
            {
                moveInput = Vector2.up;
                dangNhanLenh = true;
            }
            else if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow))
            {
                moveInput = Vector2.down;
                dangNhanLenh = true;
            }
            else if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow))
            {
                moveInput = Vector2.left;
                dangNhanLenh = true;
            }
            else if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
            {
                moveInput = Vector2.right;
                dangNhanLenh = true;
            }
        }

        if (!Input.anyKey)
        {
            moveInput = Vector2.zero;
            dangNhanLenh = false;
        }

        // Đã sửa tương thích mọi bản Unity
        rb.linearVelocity = moveInput * speed;
        UpdateAnim();
    }

    // === CHUYỂN CẢNH KHI CHẠM QUÁI ===
    void OnCollisionEnter2D(Collision2D vaCham)
    {
        if (daChuyenThanhCong || !vaCham.gameObject.CompareTag("Enemy"))
            return;

        daChuyenThanhCong = true;
        SceneManager.LoadScene(tenSceneChuyenDen);
    }

    void UpdateAnim()
    {
        if (moveInput == Vector2.zero)
        {
            anim.speed = 0;
            return;
        }
        anim.speed = 1;

        if (moveInput.x > 0) playanim("Right");
        else if (moveInput.x < 0) playanim("Left");
        else if (moveInput.y > 0) playanim("Up");
        else if (moveInput.y < 0) playanim("Down");
    }

    void playanim(string newState)
    {
        if (currentState == newState) return;
        currentState = newState;
        anim.Play(newState);
    }
}