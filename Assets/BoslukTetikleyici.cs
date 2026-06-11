using UnityEngine;

public class BoslukTetikleyici : MonoBehaviour
{
    public ZeminYonetici yonetici;

    private void OnTriggerEnter(Collider other)
    {
        // Karakter havadan düþüp (görünmez) bu alana girerse:
        if (other.CompareTag("Player"))
        {
            yonetici.YanlisHamle();
        }
    }
}