using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class AutoScrollBar : MonoBehaviour
{
    [SerializeField] float scrollSpeed = .1f;

    Scrollbar scrollbar;

    void Start()
    {
        scrollbar = GetComponent<Scrollbar>();
    }

    void Update()
    {
        if (scrollbar.value > 0.29)
        {
            scrollbar.value += Time.deltaTime * -scrollSpeed;
        }
    }

    public void ResetScrollbar()
    {
        scrollbar.value = 1;
    }

}
