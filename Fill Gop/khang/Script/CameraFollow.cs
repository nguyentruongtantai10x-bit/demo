using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
  
    public Vector3 offset = new Vector3(0, 0, -10);

    void LateUpdate()
    {
        if (target == null)
            return;

        Vector3 targetPosition = target.position + offset;

        transform.position = new Vector3(
    target.position.x,
    target.position.y,
    -10f
);
    }
}