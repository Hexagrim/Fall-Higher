using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using Unity.VisualScripting;
public class EscapeToLeave : MonoBehaviour
{
    bool left;
    public Animator T_anim;
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && !left)
        {
            StartCoroutine(Leave());
            left = true;
        }
    }


    IEnumerator Leave()
    {
        T_anim.SetTrigger("fade");
        yield return new WaitForSeconds(0.51f);
        SceneManager.LoadSceneAsync("MainMenu");


    }
}
