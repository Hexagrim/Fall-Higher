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
        anim.SetTrigger("fade");
        yield return new WaitForSeconds(0.52f);
        SceneManager.LoadSceneAsync(nextLevel);


    }
}
