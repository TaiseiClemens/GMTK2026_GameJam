using UnityEngine;

public class MazeCameraController : MonoBehaviour
{

    [SerializeField] private Transform playerTransform;
    [SerializeField] private float smoothSpeed = 0.125f;
    [SerializeField] private Transform topRightBound;
    [SerializeField] private Transform bottomLeftBound;

    private Camera cam;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cam = GetComponent<Camera>();
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 targetPosition = playerTransform.position;
        targetPosition.x = Mathf.Clamp(targetPosition.x, bottomLeftBound.position.x + cam.orthographicSize * 16f / 9f, topRightBound.position.x - cam.orthographicSize * 16f / 9f);
        targetPosition.y = Mathf.Clamp(targetPosition.y, bottomLeftBound.position.y + cam.orthographicSize, topRightBound.position.y - cam.orthographicSize);
        targetPosition.z = transform.position.z;
        transform.position = Vector3.Lerp(transform.position, targetPosition, smoothSpeed);
    }
}
