using UnityEngine;

public class BossSpownUISound : MonoBehaviour
{
    AudioSource audioSource;

    [SerializeField]AudioClip audioClip;

    public bool sound = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        if(sound == true)
        {
            audioSource.PlayOneShot(audioClip);
            sound = false;
        }
    }
}
