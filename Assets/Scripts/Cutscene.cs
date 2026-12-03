using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Cutscene : MonoBehaviour
{

    private void Start()
    {
        StartCoroutine(StartNextLevel());
    }


    IEnumerator StartNextLevel()
    {
        yield return new WaitForSeconds(19f);
        SceneManager.LoadSceneAsync("Prologue");
    }
}
