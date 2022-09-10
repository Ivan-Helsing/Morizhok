using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MusicSettings : MonoBehaviour
{
    MusicPlayer musicPlayer;
    Slider musicSlider;

    void Start()
    {
        musicPlayer = FindObjectOfType<MusicPlayer>();
        musicSlider = GetComponent<Slider>();
    }

    void Update()
    {
        musicPlayer.VolumeAdjust(musicSlider.value);
    }
}
