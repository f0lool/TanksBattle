using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DynamicSound : MonoBehaviour
{

    [SerializeField] private string soundPackName = "Shoot";
    [SerializeField] private bool use3dSound;
    private AudioSource source;
    protected void Play(Transform parent)
    {
        source = SoundHolder.Default.PlayFromSoundPack(soundPackName);
        source.transform.SetParent(parent);
        if (use3dSound)
            source.spatialBlend = 1f;
    }
    protected void TryStop()
    {
        if (source != null)
            source.Stop();
    }
}
