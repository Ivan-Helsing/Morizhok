using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MusicPlayer : MonoBehaviour
{


    AudioSource musicVolume;

    private void Start()
    {
        musicVolume = GetComponent<AudioSource>();
    }

    private void Awake()
    {
        int numMusicPlayers = FindObjectsOfType<MusicPlayer>().Length;
        if(numMusicPlayers > 1)
        {
            Destroy(gameObject);
        }
        else
        {
            DontDestroyOnLoad(gameObject);
        }
    }

    public void VolumeAdjust(float value)
    {
        musicVolume.volume = value;
    }

}
