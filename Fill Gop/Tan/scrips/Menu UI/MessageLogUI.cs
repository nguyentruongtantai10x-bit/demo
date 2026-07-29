using UnityEngine;
using TMPro;

/// <summary>
/// Hiển thị dòng text mô tả tình huống với hiệu ứng gõ chữ (typewriter).
/// </summary>
public class MessageLogUI : MonoBehaviour
{
    [SerializeField] private TMP_Text messageText;
    [SerializeField] private float charDelay = 0.02f;
    private Coroutine _typingRoutine;

    private void Awake()
    {
        // Tự động tìm TMP_Text trên cùng GameObject nếu quên kéo thả
        if (messageText == null)
        {
            messageText = GetComponent<TMP_Text>();
        }
    }

    public void ShowMessage(string message)
    {
        if (messageText == null)
        {
            Debug.LogError($"[{nameof(MessageLogUI)}] Chưa gán biến messageText hoặc không tìm thấy TextMeshProUGUI trên object này!");
            return;
        }

        if (_typingRoutine != null) StopCoroutine(_typingRoutine);
        _typingRoutine = StartCoroutine(TypeText(message));
    }

    private System.Collections.IEnumerator TypeText(string message)
    {
        messageText.text = "";
        foreach (char c in message)
        {
            messageText.text += c;
            yield return new WaitForSeconds(charDelay);
        }
    }
}