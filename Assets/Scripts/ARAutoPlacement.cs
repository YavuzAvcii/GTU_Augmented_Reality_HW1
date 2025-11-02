using UnityEngine;
using UnityEngine.XR.ARFoundation;

public class AutoPlaceOnPlane : MonoBehaviour
{
    [SerializeField] private GameObject arLayout;
    private ARPlaneManager planeManager;
    private bool isPlaced = false;

    void Start()
    {
        planeManager = FindObjectOfType<ARPlaneManager>();
        arLayout.SetActive(false);

        planeManager.planesChanged += OnPlanesChanged;
    }

    void OnPlanesChanged(ARPlanesChangedEventArgs args)
    {
        if (isPlaced || args.added.Count == 0) return;

        // Get the first detected plane
        var plane = args.added[0];
        arLayout.transform.position = plane.center;
        arLayout.transform.rotation = Quaternion.identity;
        arLayout.transform.SetParent(plane.transform);
        arLayout.SetActive(true);

        isPlaced = true;
    }
}