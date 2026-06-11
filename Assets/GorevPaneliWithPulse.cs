using UnityEngine;
using System.Collections;

public class GorevPaneliWithPulse : MonoBehaviour
{
    [Header("Gizlenecek Görev Yazýsý")]
    public GameObject yapilacaklarObjesi; // Yazýyý tutan Canvas veya Text objesi

    [Header("Zaman Ayarlarý")]
    public float ekrandaKalmaSuresi = 7f; // Yazýnýn ne kadar süre kalacaðý

    [Header("Animasyon Ayarlarý")]
    public float animasyonHizi = 2f;      // Nabýz atýþýnýn hýzý
    public float maxBuyumeOrani = 1.1f;   // Yazý en fazla ne kadar büyüsün (1.1 = %110)
    public float minKuculmeOrani = 0.9f;   // Yazý en fazla ne kadar küçülsün (0.9 = %90)

    private RectTransform rectTransform; // UI scale'ini deðiþtirmek için þart
    private Vector3 orjinalScale;         // Yazýnýn baþlangýç büyüklüðünü korumak için

    void Start()
    {
        if (yapilacaklarObjesi != null)
        {
            // UI Scale'ini kontrol etmek için RectTransform bileþenini al
            rectTransform = yapilacaklarObjesi.GetComponent<RectTransform>();

            if (rectTransform != null)
            {
                // Baþlangýç büyüklüðünü kaydet
                orjinalScale = rectTransform.localScale;

                // Oyun baþlarken kesin açýk olsun ve animasyonu baþlat
                yapilacaklarObjesi.SetActive(true);
                StartCoroutine(AnimasyonuVeKapanisiCalistir());
            }
            else
            {
                Debug.LogError("HATA: 'yapilacaklarObjesi' üzerinde RectTransform bulunamadý. Bu obje bir UI elemaný (Canvas, Text) olmalýdýr.");
            }
        }
    }

    IEnumerator AnimasyonuVeKapanisiCalistir()
    {
        float gecenSure = 0f;

        // 7 Saniye boyunca bu döngü her karede çalýþacak
        while (gecenSure < ekrandaKalmaSuresi)
        {
            gecenSure += Time.deltaTime; // Her karede geçen süreyi ekle

            // 1. ADIM: Matematiksel olarak bir nabýz efekti oluþtur
            // PingPong fonksiyonu 0 ile 1 arasýnda gidip gelen bir deðer üretir.
            // Bu deðeri animasyonHizi ile çarparak hýzýný, sonra da büyüme oranlarýmýzla birleþtirerek scale'i hesaplarýz.
            float pulseSinus = Mathf.PingPong(Time.time * animasyonHizi, maxBuyumeOrani - minKuculmeOrani);
            float guncelScaleOrani = minKuculmeOrani + pulseSinus;

            // 2. ADIM: Hesaplanan scale'i RectTransform'a uygula
            rectTransform.localScale = new Vector3(
                orjinalScale.x * guncelScaleOrani,
                orjinalScale.y * guncelScaleOrani,
                orjinalScale.z * guncelScaleOrani
            );

            // Sonraki kareye kadar bekle (Bu satýr çok önemli!)
            yield return null;
        }

        // 7 saniye dolduðunda:
        // Önce scale'i orijinal haline döndür (sonraki açýlýþta düzgün dursun)
        rectTransform.localScale = orjinalScale;

        // Ve objeyi kapatýp ekrandan sil
        yapilacaklarObjesi.SetActive(false);
    }
}