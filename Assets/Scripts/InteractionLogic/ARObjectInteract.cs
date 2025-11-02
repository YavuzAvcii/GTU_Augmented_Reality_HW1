using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Analytics;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class ARObjectInteract : MonoBehaviour
{
    private GameObject selectedObj;

    [SerializeField] private ARRaycastManager raycastManager;
    private List<ARRaycastHit> hits = new List<ARRaycastHit>();
    Color selectObjectDefColor;
    Renderer selectedObjectRenderer;

    void Update()
    {
        if (Input.GetMouseButtonDown(0)) {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

            if (Physics.Raycast(ray, out RaycastHit hit)) {
                if (hit.transform.CompareTag("Selectable")) {
                    selectedObj = hit.transform.gameObject;
                    selectedObjectRenderer = selectedObj.GetComponentInChildren<Renderer>();
                    selectObjectDefColor = selectedObjectRenderer.materials[0].color;
                    selectedObjectRenderer.materials[0].color = Color.cyan;
                    return;        
                }

                var interactable = hit.transform.GetComponent<IInteractable>();
                
                if (interactable != null)  {
                    interactable.Interact();
                }
            }
            if (selectedObj != null)
            {
                Vector2 touchPos = new Vector2(Input.mousePosition.x, Input.mousePosition.y);
                if (raycastManager.Raycast(touchPos, hits, TrackableType.AllTypes))
                {
                    Pose hitPose = hits[0].pose;
                    selectedObj.transform.position = hitPose.position;
                    selectedObjectRenderer.materials[0].color = selectObjectDefColor;

                    selectedObj = null; // keep this only after a successful move
                }
            }
        }

    }
}
