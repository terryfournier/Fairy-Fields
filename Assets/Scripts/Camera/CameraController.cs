using System;
using System.Threading;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

public class CameraController : MonoBehaviour
{
    // Contains the variables and constants used for camera settings and touch input.
    [SerializeField] private Vector2 mapTopLeft = new Vector2(-10, 10);
    [SerializeField] private Vector2 mapDownRight = new Vector2(10, -10);
    [SerializeField] private float zoomOutMin = 2;
    [SerializeField] private float zoumOutMax = 8;
    [SerializeField] private float zoomSpeed = 0.004f;

    private int scaleIndex;

    // Reference to the camera component.
    private Camera cam;

    // Stores the initial touch position for camera movement.
    private Vector3 touchStart;

    // Indicates whether the camera is locked or unlocked.
    private bool isLock = false;

    private bool isZooming = false;

    // Initializes the camera component attached to the object.
    private void Start()
    {
        cam = transform.GetComponent<Camera>();
    }

    private void Update()
    {
        // Check if the user has started a single touch gesture
        if (Input.touchCount == 1
            && Input.GetTouch(0).phase == TouchPhase.Began)
        {
            // Record the starting point of the touch gesture in world coordinates
            touchStart = cam.ScreenToWorldPoint(Input.mousePosition);
        }

        if (isLock)
        {
            return;
        }

        // Check if the user is moving a single finger on the screen, but not starting a new touch gesture
        if (Input.touchCount == 1
            && !(Input.GetTouch(0).phase == TouchPhase.Began))
        {
            if (isZooming)
            {
                isZooming = false;
                touchStart = cam.ScreenToWorldPoint(Input.mousePosition);
            }

            // Calculate the direction of the movement by subtracting the current mouse position from the starting touch position
            Vector3 direction = touchStart - cam.ScreenToWorldPoint(Input.mousePosition);

            // Move the camera in the direction of the movement, while clamping its position to prevent it from moving outside of a certain boundary
            cam.transform.position = ClampCamera(cam.transform.position + direction);
        }
        // Check if the user is using two fingers on the screen
        else if (Input.touchCount == 2)
        {
            isZooming = true;

            // Get the two touches
            Touch touchZero = Input.GetTouch(0);
            Touch touchOne = Input.GetTouch(1);

            // Calculate the previous positions of the two touches by subtracting the delta position (movement since last frame) from the current position
            Vector2 touchZeroPrevPos = touchZero.position - touchZero.deltaPosition;
            Vector2 touchOnePrevPos = touchOne.position - touchOne.deltaPosition;

            // Calculate the distance between the two touches in the previous frame
            float prevMagnitude = (touchZeroPrevPos - touchOnePrevPos).magnitude;

            // Calculate the distance between the two touches in the current frame
            float currentMagnitude = (touchZero.position - touchOne.position).magnitude;

            // Calculate the difference in distance between the two touches, which represents the amount of zooming
            float difference = currentMagnitude - prevMagnitude;

            // Zoom the camera by the calculated amount, scaled by the zoom speed
            Zoom(difference * zoomSpeed);
        }
    }

    public void ScaleIndex(int _index)
    {
        if (_index >= scaleIndex)
        {
            //MaxBottomDown is our objectif for the level 3 the over value have been found with an equation (I don't know how to say in english)
            Vector2 originBottomDown = new Vector2(10.0f, -9.85f);
            Vector2 MaxBottomDown = new Vector2(50.8f, -50.8f);
            Vector2 halfMaxSize = new Vector2((MaxBottomDown.x - mapDownRight.x) / 2, (MaxBottomDown.y - mapDownRight.y) / 2);
            //float value = ((0.45f) * (_index * _index));
            //Debug.Log(value);
            mapDownRight = new Vector2(mapDownRight.x + halfMaxSize.x * (_index - 1), mapDownRight.y + halfMaxSize.y * (_index - 1));
        }
    }

    // This function sets the lock to true, indicating that the camera should not be moved or zoomed.
    public void Lock() { isLock = true; }

    // This function sets the lock to false, allowing the camera to be moved and zoomed.
    public void Unlock() { isLock = false; }

    // Zooms the camera in or out based on the given increment.
    private void Zoom(float increment)
    {
        // Zoom the camera in or out based on the given increment
        cam.orthographicSize = Mathf.Clamp(cam.orthographicSize - increment, zoomOutMin, zoumOutMax);
        // Clamp the camera position to ensure it stays within the desired boundaries
        cam.transform.position = ClampCamera(cam.transform.position);
    }

    // Clamps the camera position to ensure it stays within the desired boundaries
    private Vector3 ClampCamera(Vector3 targetPosition)
    {
        // Calculate the camera width and height based on the orthographic size and aspect ratio
        float camWidth = cam.orthographicSize * cam.aspect;
        float camHeight = cam.orthographicSize;

        // Calculate the minimum and maximum X and Y values for the camera boundaries
        float minX = mapTopLeft.x + camWidth;
        float maxX = mapDownRight.x - camWidth;
        float minY = mapTopLeft.y - camHeight;
        float maxY = mapDownRight.y + camHeight;

        // Clamp the camera position to ensure it stays within the desired boundaries
        float newX = Mathf.Clamp(targetPosition.x, minX, maxX);
        float newY = Mathf.Clamp(targetPosition.y, maxY, minY);

        // Return the clamped camera position
        return new Vector3(newX, newY, -10f);
    }
}
