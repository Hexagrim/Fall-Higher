
using UnityEngine;

public class FootStep : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip footstepClip;
    [SerializeField] private float stepInterval = 0.35f;

    public PlayerMovement pm;
    private float timer;

    void Start()
    {

    }

    void Update()
    {
        if (Input.GetAxisRaw("Horizontal") != 0f)
        {

            timer -= Time.deltaTime;

            if (timer <= 0f)
            {
                PlayFootstep();
                timer = stepInterval;


            }

        }
        else
        {
            timer = 0f; 

        }
    }

    void PlayFootstep()
    {
        audioSource.pitch = Random.Range(0.85f , 1.5f);
        audioSource.PlayOneShot(footstepClip);
    }
}
