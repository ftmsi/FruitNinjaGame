using UnityEngine;

public class KnifeSound : MonoBehaviour
{
    public static KnifeSound instance;

    public AudioSource audioSource;
    public AudioClip sliceSound;

    void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
    }

    public void PlaySlice()
    {
        audioSource.pitch = Random.Range(0.9f, 1.1f);
        audioSource.PlayOneShot(sliceSound);
    }
}