using UnityEngine;

public class Knocking : MonoBehaviour
{
    public AudioSource knockingSFX;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            knockingSFX.Play();
        }
    }
}
