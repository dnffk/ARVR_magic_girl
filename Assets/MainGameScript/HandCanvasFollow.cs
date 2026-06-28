using UnityEngine;

public class HandCanvasFollow : MonoBehaviour
{
    [Header("Follow Target")]
    [SerializeField] private Transform rightHandTarget;
    [SerializeField] private Transform cameraTransform;

    [Header("Offset")]
    [SerializeField] private Vector3 positionOffset = new Vector3(0f, 0.04f, 0.02f);

    [Header("Follow")]
    [SerializeField] private float followSpeed = 20f;

    [Header("Visibility")]
    [SerializeField] private bool hideWhenHandMissing = true;

    private Canvas canvas;

    void Awake()
    {
        canvas = GetComponent<Canvas>();
    }

    void Start()
    {
        if (cameraTransform == null)
        {
            cameraTransform = Camera.main.transform;
        }
    }

    void LateUpdate()
    {
        if (rightHandTarget == null)
        {
            if (hideWhenHandMissing && canvas != null)
            {
                canvas.enabled = false;
            }

            return;
        }

        if (canvas != null)
        {
            canvas.enabled = true;
        }

        Vector3 targetPosition =
            rightHandTarget.position +
            rightHandTarget.right * positionOffset.x +
            rightHandTarget.up * positionOffset.y +
            rightHandTarget.forward * positionOffset.z;

        transform.position = Vector3.Lerp(
            transform.position,
            targetPosition,
            Time.deltaTime * followSpeed
        );

        transform.LookAt(cameraTransform);
        transform.Rotate(0f, 180f, 0f);
    }
}