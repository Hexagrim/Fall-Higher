using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Enemy : MonoBehaviour
{
    public Animator T_anim;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {

            StartCoroutine(KillPlayer(collision.GetComponent<PlayerMovement>()));
        }
    }


    IEnumerator KillPlayer(PlayerMovement player)
    {
        if (player.killed) yield break;
        else
        {
            player.killed = true;
            player.Kill();
            AudioManager.Instance.PlaySFX(AudioManager.Instance.thump);
            yield return new WaitForSeconds(0.5f);

            T_anim.SetTrigger("fade");

            AudioManager.Instance.PlaySFX(AudioManager.Instance.swoosh);
            yield return new WaitForSeconds(0.51f);

            SceneManager.LoadSceneAsync(SceneManager.GetActiveScene().name);
        }

    }
}
