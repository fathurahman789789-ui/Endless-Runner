using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager instance;
    public AudioSource sfxSource;
    public AudioClip coinSound;
    public AudioClip crashSound;

    void Awake()
    {
        instance = this;
    }

    public void PlayCoin()
    {
        sfxSource.PlayOneShot(coinSound);
    }

    public void PlayCrash()
    {
        sfxSource.PlayOneShot(crashSound);
    }
}