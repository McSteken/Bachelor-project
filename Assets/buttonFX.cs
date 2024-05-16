using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class buttonFX : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip hover;
    public AudioClip click;
    public AudioClip checkBox;

    public void HoverSound()
    {
        audioSource.PlayOneShot(hover);}
    public void ClickSound()
    {
        audioSource.PlayOneShot(click);
    }
    public void CheckBoxSound()
    {
        audioSource.PlayOneShot(checkBox);
    }
}
