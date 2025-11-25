using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Collider))]
public class TouchController : MonoBehaviour
{
    private bool isDragging = false;
    private Vector2 pastPosition;
    private GameObject selectedObject;

    void Update()
    {
        HandleMouse();
        HandleTouch();
    }

    private void HandleMouse()
    {
        if (Mouse.current == null) return;

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Vector2 mousePos = Mouse.current.position.ReadValue();
            Ray ray = Camera.main.ScreenPointToRay(mousePos);

            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                selectedObject = hit.collider.gameObject;

                if (selectedObject == gameObject)
                {
                    isDragging = true;
                    pastPosition = mousePos;
                }
            }
        }

        if (Mouse.current.leftButton.wasReleasedThisFrame)
        {
            isDragging = false;
            selectedObject = null;
        }

        if (isDragging && selectedObject == gameObject)
        {
            Vector2 currentPosition = Mouse.current.position.ReadValue();
            Move(currentPosition.x - pastPosition.x);
            pastPosition = currentPosition;
        }
    }

    private void HandleTouch()
    {
        if (Touchscreen.current == null) return;

        var touch = Touchscreen.current.primaryTouch;

        if (touch.press.wasPressedThisFrame)
        {
            Vector2 touchPos = touch.position.ReadValue();
            Ray ray = Camera.main.ScreenPointToRay(touchPos);

            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                selectedObject = hit.collider.gameObject;

                if (selectedObject == gameObject)
                {
                    isDragging = true;
                    pastPosition = touchPos;
                }
            }
        }

        if (touch.press.wasReleasedThisFrame)
        {
            isDragging = false;
            selectedObject = null;
        }

        if (isDragging && selectedObject == gameObject)
        {
            Vector2 currentPosition = touch.position.ReadValue();
            Move(currentPosition.x - pastPosition.x);
            pastPosition = currentPosition;
        }
    }

    private void Move(float speed)
    {
        transform.position += Vector3.right * speed * Time.deltaTime;
    }
}