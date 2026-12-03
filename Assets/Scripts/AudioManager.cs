
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class AudioManager : MonoBehaviour
{
    public AudioSource Music;
    public AudioSource SFX;

    public AudioClip menuMusic;
    public AudioClip mainMusic;


    public AudioClip jump, walk, land, swoosh, thump, bounce;

    public static AudioManager Instance { 
        get;
        private set; 
    }

    
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        Music.Play();
    }


    private void Update()
    {

        if(!Music.isPlaying)
        Music.Play();

        if (SceneManager.GetActiveScene().name == "MainMenu")
        {

            Music.clip = menuMusic;
            Music.volume = 0.5f;

        }
        else 
        {
            if (SceneManager.GetActiveScene().name == "Cutscene")
            {

                Music.clip = menuMusic;
                Music.volume = 0.2f;

            }
            else
            {

                Music.clip = mainMusic;
                Music.volume = 0.25f;

            }
        }



    }



    public void PlaySFX(AudioClip sfxAudio)
    {
        SFX.pitch = Random.Range(0.85f, 1.5f);
        SFX.PlayOneShot(sfxAudio);

    }

}
