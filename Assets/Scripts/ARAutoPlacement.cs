using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class AutoPlaceOnPlane : MonoBehaviour
{
    [SerializeField] private GameObject arLayout;
    private ARPlaneManager planeManager;
    private bool isPlaced = false;

    void Start()
    {
        planeManager = FindObjectOfType<ARPlaneManager>();
        arLayout.SetActive(false);
        planeManager.requestedDetectionMode = PlaneDetectionMode.Horizontal;
        DisableVerticalPlanes();
        planeManager.planesChanged += OnPlanesChanged;
    }

    void OnDestroy()
    {
        if (planeManager != null)
            planeManager.planesChanged -= OnPlanesChanged;
    }

    void OnPlanesChanged(ARPlanesChangedEventArgs args)
    {
        HideVerticalPlanes(args);

        if (isPlaced || args.added.Count == 0) return;

        // Get the first detected plane
        var plane = args.added[0];

        // Place the AR layout on top of that plane
        arLayout.transform.position = plane.center;
        arLayout.transform.rotation = Quaternion.identity;

        // ✅ Detach from the plane to stop following updates
        arLayout.transform.SetParent(null);

        arLayout.SetActive(true);
        isPlaced = true;

        // Disable all planes
        // foreach (var p in planeManager.trackables)
        //     p.gameObject.SetActive(false);

        // planeManager.enabled = false;
    }
    
    private void DisableVerticalPlanes()
    {
        foreach (var plane in planeManager.trackables)
        {
            if (plane.alignment == PlaneAlignment.Vertical)
            {
                plane.gameObject.SetActive(false);
            }
        }
    }
    private void HideVerticalPlanes(ARPlanesChangedEventArgs args)
    {
        foreach (var plane in args.added)
        {
            if (plane.alignment == PlaneAlignment.Vertical)
                plane.gameObject.SetActive(false);
        }

        foreach (var plane in planeManager.trackables)
        {
            if (plane.alignment == PlaneAlignment.Vertical)
                plane.gameObject.SetActive(false);
        }
    }
}