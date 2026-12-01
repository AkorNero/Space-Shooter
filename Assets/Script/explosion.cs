using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class explosion : MonoBehaviour
{
    [SerializeField]
    private AudioClip _explosionAudio;
    private AudioSource _audioSource;
    void Start()
    {
        _audioSource = gameObject.GetComponent<AudioSource>();
        Destroy(this.gameObject, 3f);
        _audioSource.clip = _explosionAudio;
        _audioSource.Play();
    }
}
