using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public AudioClip testSound;

    private float lastSoundTime = 0;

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
    
    private void Start()
    {
        GameManager.playSoundAt += PlaySoundAt;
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
    }
}
