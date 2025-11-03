using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class InfiniteBall : MonoBehaviour, IInteractable
{   
    [SerializeField] float rotateSpeed = 5f;
    [SerializeField] float objectSpawnPos = 1.5f;
    [SerializeField] Transform user;
    [SerializeField] GameObject hamburger;
    [SerializeField] GameObject banana;
    [SerializeField] GameObject UIElements;

    bool isButtonON = false;
    public void Interact() {
        isButtonON = !isButtonON;
        UIElements.SetActive(isButtonON);
    }

    private void Update() {
        transform.Rotate(0f, rotateSpeed, 0f);
    }

    public void GiveBanana() {
        Vector3 directionVec = user.position -transform.position;
        directionVec = directionVec / objectSpawnPos;
        Vector3 spawnPos = transform.position + directionVec;
        GameObject.Instantiate(banana, spawnPos, Quaternion.identity);
    }

    public void GiveHamburger() {
        Vector3 directionVec = user.position -transform.position;
        directionVec = directionVec / 2;
        Vector3 spawnPos = transform.position + directionVec;
        GameObject.Instantiate(hamburger, spawnPos, Quaternion.identity);
    }
}
