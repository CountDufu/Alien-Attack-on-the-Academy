using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SoundManager : MonoBehaviour
{
    public Slider masterVolumeSlider;
    void Start()
    {
        if (PlayerPrefs.HasKey("MasterVolume"))
            LoadVolume();       //Loads the selected volume
        else
        {
            PlayerPrefs.SetFloat("MasterVolume", 1);
            LoadVolume();   //Default value for the master volume
        }
    }

    public void SetVolume()
    {
        AudioListener.volume = masterVolumeSlider.value;    //The master volume is set to the audio lister volume
    }

    public void SaveVolume()
    {
        PlayerPrefs.SetFloat("MasterVolume", masterVolumeSlider.value); //The current volume value is saved as the master volume sound

    }
    public void LoadVolume()
    {
        masterVolumeSlider.value = PlayerPrefs.GetFloat("MasterVolume");    //This method calls the masterVolume slider once the key is pressed (upon start)
    }
}
