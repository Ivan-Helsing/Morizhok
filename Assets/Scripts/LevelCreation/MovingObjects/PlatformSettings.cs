using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;

public class PlatformSettings : MonoBehaviour
{
    [SerializeField] GameObject playerParent;
    [SerializeField] GameObject player;

    bool onPlatform = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            onPlatform = true;
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.tag == "Player")
        {
            onPlatform = false;
        }
    }

    private void FixedUpdate()
    {
        if (!onPlatform)
        {
            player.transform.parent = playerParent.transform;
        }
        else
        {
            player.transform.parent = transform;
        }
    }

}
