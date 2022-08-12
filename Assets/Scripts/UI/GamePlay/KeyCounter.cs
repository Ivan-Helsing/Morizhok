using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class KeyCounter : MonoBehaviour
{
    [SerializeField] Image keyObject;

    
    public void CollectKey()
    {
        Instantiate(keyObject, gameObject.transform);
    }


}
