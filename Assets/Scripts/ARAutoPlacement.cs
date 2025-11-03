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

    void OnDestroy()
    {
        if (planeManager != null)
            planeManager.planesChanged -= OnPlanesChanged;
    }

    void OnPlanesChanged(ARPlanesChangedEventArgs args)
    {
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
}