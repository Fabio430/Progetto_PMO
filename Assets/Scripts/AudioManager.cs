using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Audio Sources")]
    [SerializeField] private AudioSource musicSource; // For Background Music
    [SerializeField] private AudioSource sfxSource;   // For Sound Effects

    [Header("Sound Clips")]
    [SerializeField] private AudioClip paddleHit;
    [SerializeField] private AudioClip wallHit;
    [SerializeField] private AudioClip brickHit;       
    [SerializeField] private AudioClip brickDestroy;   
    [SerializeField] private AudioClip laserShoot;
    [SerializeField] private AudioClip powerUpSpawn;
    [SerializeField] private AudioClip powerUpCollect;
    [SerializeField] private AudioClip lifeLost;
    [SerializeField] private AudioClip gameWin;

    public AudioClip PaddleHit => paddleHit;
    public AudioClip WallHit => wallHit;
    public AudioClip BrickHit => brickHit;
    public AudioClip BrickDestroy => brickDestroy;
    public AudioClip LaserShoot => laserShoot;
    public AudioClip PowerUpSpawn => powerUpSpawn;
    public AudioClip PowerUpCollect => powerUpCollect;
    public AudioClip LifeLost => lifeLost;
    public AudioClip GameWin => gameWin;

    void Awake()
    {
        // Standard Singleton Setup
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

    // Helper method to play a single sound effect
    public void PlaySFX(AudioClip clip, float volume = 1.0f)
    {
        if (clip != null && sfxSource != null)
        {
            // PlayOneShot allows multiple sounds to overlap
            sfxSource.PlayOneShot(clip, volume);
        }
    }

    public void PlayMusic(AudioClip clip)
    {
        if (musicSource == null || clip == null) return;
        
        musicSource.clip = clip;
        musicSource.loop = true;
        musicSource.Play();
    }
}
