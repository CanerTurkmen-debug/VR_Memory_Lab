using UnityEngine;

public class ZeminDokunma : MonoBehaviour
{
    public ZeminYonetici yonetici;
    public bool guvenliMi = false;

    private void OnCollisionEnter(Collision collision)
    {
        // Karakter (katý olan) bu zemine ayak bastýðýnda:
        if (collision.gameObject.CompareTag("Player"))
        {
            // Eðer zemin güvenli deðilse baþa postala
            if (!guvenliMi)
            {
                yonetici.YanlisHamle();
            }
        }
    }
}