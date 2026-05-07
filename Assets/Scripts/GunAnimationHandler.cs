using UnityEngine;

public class GunAnimationHandler : MonoBehaviour
{
    [Header("Audio")]
    AudioSource audioSource;
    public AudioClip muzzleReport;
    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }
    void muzzleFlash()
    {
        audioSource.PlayOneShot(muzzleReport);
        Debug.Log("Bang!");
    }
}
