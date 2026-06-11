using UnityEngine;
using TMPro;
using UnityEngine.InputSystem; // Klavye tuþlarýný dinlemek için eklendi
using UnityEngine.SceneManagement;

public class Zamanlayici : MonoBehaviour
{
    [Header("Zaman Ayarlarý")]
    public float baslangicSuresi = 60f;

    [Header("Ekranda Gösterme")]
    public TextMeshProUGUI zamanYazisi;

    private float kalanSure;

    // 0: Bekliyor | 1: Sayýyor | 2: Duraklatýldý
    private int sayacDurumu = 0;

    void Start()
    {
        kalanSure = baslangicSuresi;
        ZamaniEkranaYazdir(kalanSure); // Oyun baþlar baþlamaz süreyi ekrana yaz ama saymaya baþlama
    }

    void Update()
    {
        // Klavyeden 2 tuþuna basýldý mý?
        if (Keyboard.current != null && Keyboard.current.digit2Key.wasPressedThisFrame)
        {
            if (sayacDurumu == 0) // Hiç baþlamadýysa
            {
                sayacDurumu = 1; // Saymaya baþla
            }
            else if (sayacDurumu == 1) // Þu an sayýyorsa
            {
                sayacDurumu = 2; // Durdur (Mola)
            }
            else if (sayacDurumu == 2) // Duraklatýlmýþsa
            {
                kalanSure = baslangicSuresi; // Süreyi fulle
                sayacDurumu = 1; // Tekrar saymaya baþla
            }
        }

        // Eðer sayacýn motoru çalýþýyorsa (Durum 1 ise)
        if (sayacDurumu == 1)
        {
            if (kalanSure > 0)
            {
                kalanSure -= Time.deltaTime;
                ZamaniEkranaYazdir(kalanSure);
            }
            else
            {
                kalanSure = 0;
                sayacDurumu = 0; // Motoru durdur
                ZamanDoldu();
            }
        }
    }

    void ZamaniEkranaYazdir(float sure)
    {
        if (zamanYazisi != null)
        {
            float dakika = Mathf.FloorToInt(sure / 60);
            float saniye = Mathf.FloorToInt(sure % 60);
            zamanYazisi.text = string.Format("{0:00}:{1:00}", dakika, saniye);

            // Son 10 saniyede kýzarsýn, deðilse beyaz dursun (baþtan baþlayýnca rengi düzelsin diye)
            if (sure <= 10f && sure > 0)
            {
                zamanYazisi.color = Color.red;
            }
            else
            {
                zamanYazisi.color = Color.white;
            }
        }
    }

    void ZamanDoldu()
    {
        Debug.Log("SÜRE BÝTTÝ! LEVEL BAÞA SARIYOR...");
        if (zamanYazisi != null) zamanYazisi.text = "SÜRE BÝTTÝ!";
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}