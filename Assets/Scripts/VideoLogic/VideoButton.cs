using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Video;

public class VideoButton : MonoBehaviour, IInteractable
{
    [SerializeField] VideoPlayer videoObject;
    [SerializeField] VideoClip clip;
    [SerializeField] bool VideoResWrong = false;
    bool isPlaying = false;
    private Vector3 defaultScale;
    private Quaternion defaultRotation;

    public void Start() {
        defaultScale = videoObject.transform.localScale;
        defaultRotation = videoObject.transform.localRotation;
    } 

    public void Interact() {
        if (isPlaying) {
            GetComponent<Renderer>().material.color = Color.red;
            isPlaying = false;
            videoObject.Stop();
            videoObject.transform.localScale = defaultScale;
            videoObject.transform.localRotation = defaultRotation;
        }
        else {
            if (VideoResWrong) {
                Vector3 newScale = new Vector3(videoObject.transform.localScale.x, videoObject.transform.localScale.z, videoObject.transform.localScale.y);
                videoObject.transform.localScale = newScale;
                videoObject.transform.Rotate(90f, 0f, 0f); 
            }
            GetComponent<Renderer>().material.color = Color.green;
            videoObject.clip = clip;
            isPlaying = true;
            videoObject.Play();
        }
    }
}
