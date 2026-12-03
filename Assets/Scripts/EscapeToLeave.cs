using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
public class EscapeToLeave : MonoBehaviour
{
    bool left;
    bool restarted;
    public Animator T_anim;
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && !left)
        {
            StartCoroutine(Leave());
            left = true;
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            StartCoroutine(Replay());
            restarted = true;
        }
    }


    IEnumerator Leave()
    {
        T_anim.SetTrigger("fade");

        AudioManager.Instance.PlaySFX(AudioManager.Instance.swoosh);
        yield return new WaitForSeconds(0.51f);
        SceneManager.LoadSceneAsync("MainMenu");


    }

    IEnumerator Replay()
    {
        T_anim.SetTrigger("fade");

        AudioManager.Instance.PlaySFX(AudioManager.Instance.swoosh);
        yield return new WaitForSeconds(0.51f);
        SceneManager.LoadSceneAsync(SceneManager.GetActiveScene().name);
    }
}
