using UnityEngine;
using UnityEngine.XR.ARFoundation;
using System.Collections.Generic;

[RequireComponent(typeof(ARPlaneManager))]
public class ARLevelPlacer : MonoBehaviour
{
    private ARPlaneManager planeManager;
    public Transform levelRoot; // assign your ARLevelLayout here
    private bool placed = false;

    void Awake()
    {
        planeManager = GetComponent<ARPlaneManager>();
    }

    void OnEnable()
    {
        planeManager.planesChanged += OnPlanesChanged;
    }

    void OnDisable()
    {
        planeManager.planesChanged -= OnPlanesChanged;
    }

    void OnPlanesChanged(ARPlanesChangedEventArgs args)
    {
        if (placed) return;

        foreach (var plane in args.added)
        {
            // Move your entire designed level to the first detected plane
            levelRoot.position = plane.center;
            levelRoot.rotation = Quaternion.identity;
            placed = true;

            // Optional: disable plane visuals after placement
            foreach (var p in planeManager.trackables)
                p.gameObject.SetActive(false);

            planeManager.enabled = false; // stop plane detection if you don't need more
            break;
        }
    }
}