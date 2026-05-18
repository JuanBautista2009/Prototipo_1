using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InteractiveArea : MonoBehaviour
{
    UIManager uiManagerScript;

    void Start()
    {
        uiManagerScript = GameObject.FindObjectOfType<UIManager>();
    }

    void Update()
    {
        
    }

    void OnTriggerEnter(Collider other){
        Interactable interactableScript = other.GetComponent<Interactable>();
        if(interactableScript != null){
            uiManagerScript.ShowCartelPresione();
    }
    }
    void OnTriggerExit(Collider other){
        uiManagerScript.HideCartelPresione();
    }

}
