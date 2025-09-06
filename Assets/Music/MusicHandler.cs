using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MusicHandler : MonoBehaviour
{
    
    void Awake()
    {
        DontDestroyOnLoad(this);    //This means that the audio source will not destroy the object attached to it
    }
}
