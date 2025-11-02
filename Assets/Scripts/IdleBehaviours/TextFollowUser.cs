using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.VisualScripting.FullSerializer;
using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.UIElements;

public class TextFollowUser : MonoBehaviour
{
    [SerializeField] Transform player;

    void Update()
    {
        transform.LookAt(player);
        transform.forward = -transform.forward;
    }
}
