using System;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public AudioClip[] sounds;
    public AudioSource audioSource;
    
    public static AudioManager Instance;

    private void Awake()
    {
        Instance = this;
    }


    public void PlaySound(string name)
    {
        AudioClip c=Array.Find(sounds, sound => sound.name ==name);
        if(c==null) return;
        audioSource.PlayOneShot(c);
    }
}
