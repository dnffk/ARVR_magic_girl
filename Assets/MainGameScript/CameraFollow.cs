using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform cameraTransform;
    public float distance = 1.2f;

    void Start()
    {
        if (cameraTransform == null)
            cameraTransform = Camera.main.transform;
    }

    void LateUpdate()
    {
        if (cameraTransform == null) return;

        //카메라 앞 일정 거리 위치
        transform.position = cameraTransform.position + cameraTransform.forward * distance;

        transform.LookAt(cameraTransform);
        transform.Rotate(0, 180f, 0);
    }
}