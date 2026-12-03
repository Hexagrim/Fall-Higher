
using UnityEngine;
using Unity.Cinemachine;

public class CameraDrag : MonoBehaviour
{
    [SerializeField] private float dragSpeed = 0.15f;
    [SerializeField] private float returnSpeed = 6f;

    private CinemachineCamera cam;
    private Transform target;

    private Transform dragTarget;

    private bool dragging;

    void Awake()
    {
        cam = GetComponent<CinemachineCamera>();

        target = cam.Target.TrackingTarget;

        GameObject obj = new GameObject("drag target");
        dragTarget = obj.transform;

        dragTarget.position = target.position;

        cam.Target.TrackingTarget = dragTarget;
    }

    void LateUpdate()
    {
        if (Input.GetMouseButtonDown(0))
        {
            dragging = true;
            dragTarget.position = Camera.main.transform.position + Vector3.down * 9;
        }

        if (Input.GetMouseButton(0) && dragging)
        {
            float x = Input.GetAxis("Mouse X");
            float y = Input.GetAxis("Mouse Y");

            dragTarget.position -= new Vector3(x, y, 0) * dragSpeed;

        }

        if (Input.GetMouseButtonUp(0))
        {
            dragging = false;
        }

        if (!dragging)
        {
            Vector3 targetPosition = target.position ;

            dragTarget.position = Vector3.Lerp(
                dragTarget.position,
                targetPosition,
                returnSpeed * Time.deltaTime
            );
        }
    }

    void OnDestroy()
    {
        if (dragTarget != null)
            Destroy(dragTarget.gameObject);

    }

}
