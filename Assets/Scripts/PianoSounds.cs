
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PianoSounds : MonoBehaviour
{
    public AudioSource sound1;
    public AudioSource sound2;
    public AudioSource sound3;
    public AudioSource sound4;
    public AudioSource sound5;
    public AudioSource sound6;
    public AudioSource sound7;
    public AudioSource sound8;
    public AudioSource sound9;

    private List<AudioSource> audioSources = new();
    // Start is called before the first frame update
    void Start()
    {
        audioSources.Add(sound1);
        audioSources.Add(sound2);
        audioSources.Add(sound3);
        audioSources.Add(sound4);
        audioSources.Add(sound5);
        audioSources.Add(sound6);
        audioSources.Add(sound7);
        audioSources.Add(sound8);
        audioSources.Add(sound9);
    }
    void Update()
    {
        
    }
    public void RandomSound()
    {
        audioSources[Random.Range(0,9)].Play();
    }
}
