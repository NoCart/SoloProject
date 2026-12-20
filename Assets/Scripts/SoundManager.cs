using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundManager : MonoBehaviour
{

    // Tracks

    public AmbienceData ambienceData;

    public AudioSource windPlayer;

    public AudioClip inGameMusic;
    public AudioClip mainMenuMusic;
    public AudioClip gameOverMusic;


    private float lastSoundTime = 0;

    AudioSource backgroundMusicSource;

    public enum SoundTypes
    {
        Default = 0,
        Impact = 1
    }

    Dictionary<int, float> delayForType = new Dictionary<int, float>()
    {
        {0, 0f},
        {1, 0.2f}
    };

    private void Awake()
    {
        GameManager.openMainMenu += OnMainMenuOpen;
        GameManager.closeMainMenu += OnMainMenuClose;
        GameManager.gameEnd += OnGameOver;
    }
    private void Start()
    {
        GameManager.playSoundAt += PlaySoundAt;
        backgroundMusicSource = GetComponent<AudioSource>();
    }

    public void FixedUpdate()
    {

        // Play wind sound based on player speed
        float limitedSpeed = Mathf.Clamp(ambienceData.playerSpeed, 0, 40);
        float volume = MapRange(limitedSpeed, 0, 40, 0, 1);
        float pitch = MapRange(limitedSpeed, 0, 40, -1, 2);

        windPlayer.volume = volume;
        windPlayer.pitch = pitch;
        
        
    }

    // Signals

    public void OnMainMenuOpen()
    {
        SetBackgroundMusic(mainMenuMusic);
    }

    public void OnMainMenuClose()
    {
        SetBackgroundMusic(inGameMusic);
    }

    public void OnGameOver()
    {
        //SetBackgroundMusic(gameOverMusic);
    }


    // Sound Manager functions
    public void SetBackgroundMusic(AudioClip song)
    {
        backgroundMusicSource.clip = song;
        backgroundMusicSource.Play();
    }
    public void PlaySoundAt(Vector3 position, AudioClip sound, int soundType)
    {
        if (Time.time <= lastSoundTime + delayForType[soundType])
        {
            return;
        }
        lastSoundTime = Time.time;
        // Needs to destroy sound sources after use
        GameObject source = new GameObject();
        source.transform.position = position;
        source.AddComponent<AudioSource>();
        source.tag = "SoundSource";

        if (soundType == (int)SoundTypes.Impact)
        {
            source.GetComponent<AudioSource>().pitch = UnityEngine.Random.Range(0.8f, 1.2f);
        }

        source.GetComponentInParent<AudioSource>().PlayOneShot(sound);
    }

    private void Update()
    {
        GameObject[] sources = GameObject.FindGameObjectsWithTag("SoundSource");
        foreach (var item in sources)
        {
            if (item.GetComponent<AudioSource>().isPlaying == false)
            {
                GameObject.Destroy(item);
            }
        }
    }

    private void OnDestroy()
    {
        GameManager.playSoundAt -= PlaySoundAt;
        GameManager.openMainMenu -= OnMainMenuOpen;
        GameManager.closeMainMenu -= OnMainMenuClose;
        GameManager.gameEnd -= OnGameOver;
    }

    private float MapRange(float value, float a1, float a2, float b1, float b2)
    {
        return b1 + ( (value - a1) * (b2 - b1) ) / (a2 - a1); // Map range formula
    }
}
