using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    // Start is called before the first frame update
    public static SoundManager instance { get; private set; }
    private AudioSource source;

    private void Awake()
    {
        source = GetComponent<AudioSource>();
        //Keep this object even when we go to new scene

        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);

        }
        //dESTORY DUPLICATE GAME OBJECT
        else if (instance !=null&&instance!=this) { 
            Destroy(gameObject);
        }
    }
    public void PlaySound(AudioClip _sound)
    {
        source.PlayOneShot(_sound);
    }
  
}
