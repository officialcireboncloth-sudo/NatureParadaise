using UnityEngine;

public class Land : MonoBehaviour
{
    public enum LandStatus
    {
        Soil,
        Farmland,
        Watered
    }

    public LandStatus landStatus = LandStatus.Soil;

    public Material soilMat;
    public Material farmlandMat;
    public Material wateredMat;

    public GameObject select;

    private Renderer rend;

    void Start()
    {
        rend = GetComponent<Renderer>();

        if (select == null)
        {
            Transform child = transform.Find("Select");
            if (child != null)
            {
                select = child.gameObject;
            }
        }

        if (select != null)
        {
            select.SetActive(false);
        }

        SwitchLandStatus(landStatus);
    }

    public void Select(bool toggle)
    {
        if (select != null)
        {
            select.SetActive(toggle);
        }
    }

    public void SwitchLandStatus(LandStatus statusToSwitch)
    {
        landStatus = statusToSwitch;

        if (rend == null) return;

        switch (statusToSwitch)
        {
            case LandStatus.Soil:
                if (soilMat != null)
                    rend.material = soilMat;
                break;

            case LandStatus.Farmland:
                if (farmlandMat != null)
                    rend.material = farmlandMat;
                break;

            case LandStatus.Watered:
                if (wateredMat != null)
                    rend.material = wateredMat;
                break;
        }
    }

    public void Interact()
    {
        // simulasi cangkul: hanya 1x, dari Soil jadi Farmland
        if (landStatus == LandStatus.Soil)
        {
            Debug.Log("Cangkul tanah");
            SwitchLandStatus(LandStatus.Farmland);
        }
        else
        {
            Debug.Log("Tanah sudah dicangkul");
        }
    }
}