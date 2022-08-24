using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MisteryPlatform : MonoBehaviour
{
    [SerializeField] GameObject platform;
    [SerializeField] GameObject arrowPlus;
    [SerializeField] GameObject arrowMinus;

    Vector3 arrowsSize = new Vector3(1f, 1f, 1f);

    // Start is called before the first frame updatew
    void Start()
    {
        platform.transform.localScale = new Vector3(transform.localScale.x, platform.transform.localScale.y, platform.transform.localScale.z);
        gameObject.transform.localScale = arrowsSize;

        SetLocalScale();
        SetArrowsPosition();
        Invoke("HidePlatform", 3f);
    }

    private void SetArrowsPosition()
    {
        arrowPlus.transform.localPosition = new Vector3(platform.transform.localScale.x / 2 + 0.25f, arrowPlus.transform.position.y, platform.transform.localPosition.z);
        arrowPlus.transform.Rotate(90f, 0f, 180f);
        
        arrowMinus.transform.localPosition = new Vector3(-platform.transform.localScale.x / 2 - 0.25f, arrowMinus.transform.position.y, platform.transform.localPosition.z);
        arrowMinus.transform.Rotate(90f, 0f, 0f);
    }

    public void HidePlatform()
    {
        if (platform.GetComponent<MeshRenderer>().enabled == false) { platform.GetComponent<MeshRenderer>().enabled = true; }

        else { platform.GetComponent<MeshRenderer>().enabled = false; }
    }

    private void SetLocalScale()
    {
        arrowPlus.transform.localScale = arrowsSize;
        arrowMinus.transform.localScale = arrowsSize;
    }

}
