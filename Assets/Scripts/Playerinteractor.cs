using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteraction : MonoBehaviour
{
    public Camera mainCamera;
    public float mouseRayDistance = 100f;

    private Land currentLand;

    void Start()
    {
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }
    }

    void Update()
    {
        HoverLand();
        ClickLand();
    }

    void HoverLand()
    {
        if (mainCamera == null || Mouse.current == null)
        {
            ClearSelection();
            return;
        }

        Ray ray = mainCamera.ScreenPointToRay(Mouse.current.position.ReadValue());

        if (Physics.Raycast(ray, out RaycastHit hit, mouseRayDistance))
        {
            Land land = hit.collider.GetComponent<Land>();

            if (land == null)
            {
                land = hit.collider.GetComponentInParent<Land>();
            }

            if (land != null)
            {
                if (currentLand != land)
                {
                    ClearSelection();
                    currentLand = land;
                    currentLand.ShowSelect(true);
                }

                return;
            }
        }

        ClearSelection();
    }

    void ClickLand()
    {
        if (Mouse.current == null) return;

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            if (currentLand != null)
            {
                currentLand.Interact();
            }
        }
    }

    void ClearSelection()
    {
        if (currentLand != null)
        {
            currentLand.ShowSelect(false);
            currentLand = null;
        }
    }
}