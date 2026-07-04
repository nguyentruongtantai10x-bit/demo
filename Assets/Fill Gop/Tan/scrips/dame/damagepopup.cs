using UnityEngine;

/// <summary>
/// Số damage bay lên rồi mờ dần và tự hủy. Gắn script này lên một prefab
/// có sẵn component TextMesh (GameObject -> 3D Object -> Text) hoặc để script
/// tự thêm TextMesh nếu chưa có.
/// </summary>
[RequireComponent(typeof(TextMesh))]
public class damagepopup : MonoBehaviour
{
    [Header("Chuyển động")]
    [SerializeField] private float moveUpSpeed = 1.2f;   // Tốc độ bay lên (đơn vị/giây)
    [SerializeField] private float lifeTime = 0.8f;       // Tổng thời gian tồn tại (giây)

    [Header("Màu sắc")]
    [SerializeField] private Color damageColor = Color.white;

    private TextMesh _textMesh;
    private float _timer;
    private Color _startColor;

    private void Awake()
    {
        _textMesh = GetComponent<TextMesh>();
    }

    /// <summary>
    /// Gọi ngay sau khi Instantiate để gán số damage hiển thị.
    /// </summary>
    public void Setup(int damage)
    {
        _textMesh.text = damage.ToString();
        _textMesh.color = damageColor;
        _startColor = damageColor;
        _timer = 0f;
    }

    private void Update()
    {
        // Bay lên đều theo thời gian.
        transform.position += Vector3.up * moveUpSpeed * Time.deltaTime;

        // Mờ dần về cuối vòng đời.
        _timer += Time.deltaTime;
        float alphaPercent = 1f - (_timer / lifeTime);
        _textMesh.color = new Color(_startColor.r, _startColor.g, _startColor.b, Mathf.Clamp01(alphaPercent));

        if (_timer >= lifeTime)
        {
            Destroy(gameObject);
        }
    }
}
