using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class NextRoom : MonoBehaviour
{
    public string nextLevel;

    public bool loaded = false;

    [SerializeField] Animator anim;

    private AsyncOperation preloadedScene;
    Scene oldScene;
    public string unlockLevelName;
    private void Start()
    {

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(loaded) return;
        if (collision.CompareTag("Player"))
        {
            loaded = true;
            StartCoroutine(NextScene());

        }

    }

    IEnumerator NextScene()
    {
        if(unlockLevelName != null)
        {
            PlayerPrefs.SetString(unlockLevelName, "T");
        }
        AudioManager.Instance.PlaySFX(AudioManager.Instance.swoosh);
        anim.SetTrigger("fade");
        yield return new WaitForSeconds(0.52f);
        SceneManager.LoadSceneAsync(nextLevel);


    }
}
