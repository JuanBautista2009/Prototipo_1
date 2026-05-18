using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public GameObject goCartelPresione;

    void Start(){
        goCartelPresione = GameObject.FindGameObjectWithTag("CartelPresione");
        HideCartelPresione();
    }

    public void ShowCartelPresione(){
        goCartelPresione.SetActive(true); 
    }

    public void HideCartelPresione(){
        goCartelPresione.SetActive(false);
    }
}
