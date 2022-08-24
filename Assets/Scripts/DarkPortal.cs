using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DarkPortal : MonoBehaviour
{

    private void OnTriggerEnter(Collider other)
    {
        SceneTransition transition = FindObjectOfType<SceneTransition>();
        transition.ToRoomLevel();
    }

}
