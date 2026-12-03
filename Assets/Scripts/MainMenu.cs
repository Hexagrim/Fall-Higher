using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{

    public Button level1;
    public Button level2;
    public Button level3;

    public Animator T_Anim;
    private void Update()
    {
        level1.interactable = PlayerPrefs.GetString("level1", "F") == "T";

        level2.interactable = PlayerPrefs.GetString("level2" , "F") == "T";

        level3.interactable = PlayerPrefs.GetString("level3", "F") == "T";

    }

    public void Play(string level)
    {
        StartCoroutine(StartLevel(level));
    }

    IEnumerator StartLevel(string l)
    {

        T_Anim.SetTrigger("fade");
        yield return new WaitForSeconds(0.51f);
        SceneManager.LoadSceneAsync(l);

    }

}
