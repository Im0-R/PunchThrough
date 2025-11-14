using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;

    [Header("Position Settings")]
    public Vector3 offset = new Vector3(0f, 5f, -8f);
    public float followSpeed = 5f;

    [Header("Look Settings")]
    public bool lookAtTarget = true;
    public float lookSmooth = 8f;

    private Vector3 velocity = Vector3.zero;

    void LateUpdate()
    {
        if (!target) return;

        Vector3 desiredPos = target.position + offset;
        transform.position = Vector3.SmoothDamp(transform.position, desiredPos, ref velocity, 1f / followSpeed);

        if (lookAtTarget)
        {
            Vector3 lookPoint = target.position + Vector3.up * 1f;
            Quaternion targetRot = Quaternion.LookRotation(lookPoint - transform.position);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, Time.deltaTime * lookSmooth);
        }
    }
}
