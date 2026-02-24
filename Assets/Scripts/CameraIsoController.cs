using UnityEngine;

public class CameraIsoController : MonoBehaviour
{
    [Header("Drag move")]
    public float dragSpeed = 20f;
    public KeyCode dragButton = KeyCode.Mouse0;

    [Header("Zoom")]
    public float zoomSpeed = 5f;
    public float minZoom = 5f;
    public float maxZoom = 30f;

    private Vector3 lastMousePos;

    // Calling every frame
    void Update()
    {
        HandleDrag();
        HandleZoom();
    }

    /// <summary>
    /// Handles dragging camera with click and drag action.
    /// </summary>
    void HandleDrag()
    {
        if (Input.GetKeyDown(dragButton))
        {
            lastMousePos = Input.mousePosition;
        }

        if (Input.GetKey(dragButton))
        {
            Vector3 delta = Input.mousePosition - lastMousePos;

            // We use the camera axis projected onto the floor
            Vector3 move =
                (-transform.right * delta.x + -transform.forward * delta.y) * (dragSpeed * Time.deltaTime);

            // Camera is prevented from moving vertically
            move.y = 0;

            transform.position += move;

            lastMousePos = Input.mousePosition;
        }
    }

    /// <summary>
    /// Handles zoom with click and zoom action.
    /// </summary>
    void HandleZoom()
    {
        float scroll = Input.GetAxis("Mouse ScrollWheel");

        if (scroll != 0f)
        {
            Camera.main.orthographicSize -= scroll * zoomSpeed;
            Camera.main.orthographicSize = Mathf.Clamp(Camera.main.orthographicSize, minZoom, maxZoom);
        }
    }
}
