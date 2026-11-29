using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CloneReplay : MonoBehaviour
{
    [SerializeField] private Animator animator;
    float alpha;
    private List<PlayerFrame> recording;

    public SpriteRenderer spriteRenderer;

    private void Update()
    {
        //i feel like a god making fucking ease in/out graphs with code
        spriteRenderer.color = new Color(spriteRenderer.color.r , spriteRenderer.color.g , spriteRenderer.color.b , 1 -  (alpha * alpha));
    }

    public void Initialize(List<PlayerFrame> frames)
    {
        recording = frames;
        StartCoroutine(Replay());       
    }

    private IEnumerator Replay()
    {
        StartCoroutine(ClonePlaying((recording.Count * Time.fixedDeltaTime) -0.15f));
        if (recording == null || recording.Count == 0)
            yield break;

        for (int i = 0; i < recording.Count - 1; i++)
        {
            PlayerFrame current = recording[i];
            PlayerFrame next = recording[i + 1];

            float elapsed = 0f;

            while (elapsed < Time.fixedDeltaTime)
            {
                float t = elapsed / Time.fixedDeltaTime;

                transform.position = Vector2.Lerp(current.position, next.position, t);
                transform.rotation = Quaternion.Lerp(
                    Quaternion.Euler(0, 0, current.rotation),
                    Quaternion.Euler(0, 0, next.rotation), t);

                transform.localScale = Vector3.Lerp(current.scale, next.scale, t);

                elapsed += Time.deltaTime;
                yield return null;

            }
        }

    }

    IEnumerator ClonePlaying(float duration)
    {
        float elapsed = 0f;
        while (elapsed<duration)
        {
            alpha = elapsed / duration;

            elapsed += Time.deltaTime;
            yield return null;
        }
        alpha = 1f;


        Destroy(gameObject, 1f);
    }
}