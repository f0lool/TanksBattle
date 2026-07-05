using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ConstantSound : MonoBehaviour
{
    //[SerializeField] private Movement movement;
    [SerializeField] protected AudioSource source;
    [SerializeField] private float speed = 4f;
    private float targetVolume, maxVolume = 1f;
    [SerializeField] private bool canStopSound;
    public void SetSound(AudioClip clip, float maxVolume = 1f)
    {
        source.clip = clip;
        this.maxVolume = maxVolume;
    }
    public void Play()
    {
        ChangeVolume(maxVolume);
    }
    public void Stop()
    {
        ChangeVolume(0f);
    }
    public void ForceStop()
    {
        source.volume = 0f;
        enabled = false;
        source.Stop();
    }
    private void ChangeVolume(float volume)
    {
        if (volume > 0 && !source.isPlaying)
            source.Play();
        targetVolume = volume;
        enabled = true;
    }
    private bool UpdateVolume()
    {
        source.volume = Mathf.MoveTowards(source.volume, targetVolume, speed * Time.deltaTime);
        return source.volume == targetVolume;
    }

    private void LateUpdate()
    {
        if (UpdateVolume())
        {
            if(canStopSound && source.volume <= 0f)
                source.Stop();
            enabled = false;
        }
            
    }
}
