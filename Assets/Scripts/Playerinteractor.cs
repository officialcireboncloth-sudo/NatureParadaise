using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    public float rayDistance = 1.5f;

    private Land selectedLand;

    void Update()
    {
        CheckSelection();
    }

    void CheckSelection()
    {
        RaycastHit hit;
        Vector3 origin = transform.position + transform.forward * 0.2f;

        Debug.DrawRay(origin, Vector3.down * rayDistance, Color.red);

        if (Physics.Raycast(origin, Vector3.down, out hit, rayDistance))
        {
            OnInteractableHit(hit);
        }
        else
        {
            ClearSelection();
        }
    }

    void OnInteractableHit(RaycastHit hit)
    {
        Collider other = hit.collider;

        Land land = other.GetComponent<Land>();

        if (land == null)
        {
            land = other.GetComponentInParent<Land>();
        }

        if (land == null)
        {
            ClearSelection();
            return;
        }

        if (selectedLand != land)
        {
            ClearSelection();
            selectedLand = land;
            selectedLand.Select(true);
            Debug.Log("Kena tanah");
        }
    }

    public void Interact()
    {
        if (selectedLand != null)
        {
            selectedLand.Interact();
        }
    }

    void ClearSelection()
    {
        if (selectedLand != null)
        {
            selectedLand.Select(false);
            selectedLand = null;
        }
    }
}