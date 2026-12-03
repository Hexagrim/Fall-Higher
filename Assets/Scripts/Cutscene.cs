
using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.SceneManagement;

public class Cutscene : MonoBehaviour
{
    [SerializeField] private TMP_Text[] texts;
    [SerializeField] private float fadeDuration = 0.5f;
    [SerializeField] private float skipCooldown = 1f;

    private int currentIndex;
    private float lastSkipTime;
    private bool isTransitioning;

    void Start()
    {
        foreach (TMP_Text text in texts)
        {
            text.color = new Color(1, 1, 1, 0);
        }

        StartCoroutine(FadeIn(texts[currentIndex]));
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) &&
            !isTransitioning &&
            Time.time >= lastSkipTime + skipCooldown &&
            currentIndex < texts.Length - 1)
        {
            lastSkipTime = Time.time;
            currentIndex++;
            StartCoroutine(NextText());
        }
    }

    IEnumerator NextText()
    {
        isTransitioning = true;

        TMP_Text previous = texts[currentIndex - 1];

        yield return FadeOut(previous);

        yield return FadeIn(texts[currentIndex]);

        isTransitioning = false;

        if (currentIndex == texts.Length - 1)
        {
            yield return new WaitForSeconds(2f);
            yield return FadeOut(texts[currentIndex]);
        }

    }

    IEnumerator FadeIn(TMP_Text text)
    {
        float t = 0;

        while (t < fadeDuration)
        {
            t += Time.deltaTime;

            float alpha = Mathf.Clamp01(t / fadeDuration);
            text.color = new Color(1, 1, 1, alpha);

            yield return null;

        }

        text.color = Color.white;
    }

    IEnumerator FadeOut(TMP_Text text)
    {

        float t = 0;
        Color startColor = text.color;

        while (t < fadeDuration)
        {
            t += Time.deltaTime;

            float alpha = 1 - Mathf.Clamp01(t / fadeDuration);
            text.color = new Color(1, 1, 1, alpha);

            yield return null;
        }

        text.color = new Color(1, 1, 1, 0);

        if(text == texts[currentIndex])
        {
            SceneManager.LoadSceneAsync("Prologue");
        }
    }
}
