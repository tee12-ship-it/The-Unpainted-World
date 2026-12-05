using UnityEngine;

public sealed class PlayerCameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float horizontalOffset = 2f;
    [SerializeField] private float smoothTime = 0.16f;
    private float velocityX;

    public void SetTarget(Transform followTarget)
    {
        target = followTarget;
    }

    private void LateUpdate()
    {
        if (target == null) return;
        Vector3 position = transform.position;
        position.x = Mathf.SmoothDamp(position.x, target.position.x + horizontalOffset, ref velocityX, smoothTime);
        transform.position = position;
    }
}
