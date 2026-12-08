using UnityEngine;
using UnityEngine.InputSystem;

public class SelectionController : MonoBehaviour
{
    [SerializeField] private Camera mainCamera;

    private void Update()
    {
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            DetectShapeClick();
        }
    }

    private void DetectShapeClick()
    {
        Vector2 mousePosition = Mouse.current.position.ReadValue();
        Ray ray = mainCamera.ScreenPointToRay(mousePosition);

        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            // POLYMORPHISM & ABSTRACTION: Tıklanan nesnenin Küp, Küre veya Silindir olduğunu
            // kontrol etmeden yalnızca üst sınıf (Shape) üzerinden Interact() çağrılır.
            if (hit.collider.TryGetComponent<Shape>(out Shape clickedShape))
            {
                clickedShape.Interact();
            }
        }
    }
}
