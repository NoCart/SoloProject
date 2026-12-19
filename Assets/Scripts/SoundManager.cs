using UnityEngine;

public class SoundManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public AudioClip testSound;

    private float lastSoundTime = 0;
    
    private void Start()
    {
        GameManager.playSoundAt += PlaySoundAt;
    }
    public void PlaySoundAt(Vector3 position, AudioClip sound)
    {
        if (Time.time <= lastSoundTime + 0.2)
        {
            return;
        }
        lastSoundTime = Time.time;
        // Needs to destroy sound sources after use
        GameObject source = new GameObject();
        source.transform.position = position;
        source.AddComponent<AudioSource>();
        source.tag = "SoundSource";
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
}
