using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[System.Serializable]
public struct PlayerFrame
{
    public Vector2 position;
    public float rotation;
    public Vector2 velocity;
    public Vector2 scale;
    public int animationState;
    public float animationTime;
}

public class PlayerCloneManager : MonoBehaviour
{

    [SerializeField] private GameObject clonePrefab;
    [SerializeField] private Transform player;
    [SerializeField] private Animator anim;

    [SerializeField] private Animator vigAnim;
    private List<PlayerFrame> recording = new();

    private bool isRecording;
    private int playbackIndex;

    public int maxFrames = 240;
    private GameObject clone;

    Vector3 initialPos;


    [SerializeField] private float cooldown;
    [SerializeField] private Animator volumeAnim;
    private void Start()
    {
        StartRecording();
    }


    private void Update()
    {
        if (isRecording && Input.GetKeyDown(KeyCode.E))
        {
            StartCoroutine(BounceBack());
        }

        if (recording.Count > 1) initialPos = recording[0].position;
    }
    private void FixedUpdate()
    {
        if (isRecording)
        {
            recording.Add(new PlayerFrame
            {
                position = player.position,
                rotation = player.rotation.eulerAngles.z,
                scale = player.lossyScale
                //velocity = player.GetComponent<Rigidbody2D>().linearVelocity
            });

            if (recording.Count > maxFrames)
            {
                recording.RemoveAt(0);
            }
        }


    }

    public void StartRecording()
    {
        recording = new();
        recording.Clear();

        isRecording = true;
        initialPos = transform.position;

        vigAnim.SetBool("show",false);
    }

    public void StopRecording()
    {
        isRecording = false;

        vigAnim.SetBool("show", true);
    }

    public void PlayRecording()
    {
        if (recording.Count == 0)
            return;

        GameObject clone = Instantiate(clonePrefab);

        clone.GetComponent<CloneReplay>().Initialize(recording);

    }

    IEnumerator BounceBack()
    {
        if (!isRecording) yield break;

        StopRecording();

        volumeAnim.SetTrigger("desaturate"  );

        //Debug.Log(initialPos);

        GetComponent<PlayerMovement>().enabled = false;

        transform.position = initialPos;

        yield return new WaitForSeconds(0.05f);


        GetComponent<PlayerMovement>().enabled = true;

        PlayRecording();

        yield return new WaitForSeconds(cooldown);


        StartRecording();


    }

}
