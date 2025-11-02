using UnityEngine;

public class Pickable : MonoBehaviour, IInteractable
{ 
    public void Interact() {
        GameObject.Destroy(gameObject);
    }
}
