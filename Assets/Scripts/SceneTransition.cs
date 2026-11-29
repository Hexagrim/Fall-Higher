
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class SceneTransition : MonoBehaviour
{

    //idk why the compuler tells me to add this line [NoAutoStaticsCleanup]
    //but i want it to clear static value
    public static SceneTransition Instance;

    AsyncOperation preloadOperation;
    string nextScene;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void PreloadScene(string sceneName)
    {
        nextScene = sceneName;

        preloadOperation = SceneManager.LoadSceneAsync(
            sceneName,
            LoadSceneMode.Additive
        );

        preloadOperation.allowSceneActivation = false;
    }

    public void Transition()
    {
        if (preloadOperation == null || preloadOperation.progress < 0.9f)
            return;

        StartCoroutine(SwitchScene());
    }

    IEnumerator SwitchScene()
    {

        
        preloadOperation.allowSceneActivation = true;

        while (!preloadOperation.isDone)
            yield return null;

        Scene newScene = SceneManager.GetSceneByName(nextScene);
        Scene oldScene = SceneManager.GetActiveScene();

        SceneManager.SetActiveScene(newScene);

        preloadOperation.allowSceneActivation = false;
        yield return SceneManager.UnloadSceneAsync(oldScene);
    }
}
