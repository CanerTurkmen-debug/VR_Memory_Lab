using UnityEngine;
using System.Collections.Generic;
using TMPro;

public class Level3Yonetici : MonoBehaviour
{
    public static Level3Yonetici instance;

    [Header("Oyun Ayarlarý")]
    public List<string> istenenHarfler;
    public TextMeshProUGUI bilgiEkrani;

    [Header("Ýstatistikler")]
    public int dogruHarfSayisi = 0;
    public int yanlisHarfSayisi = 0;
    public int kopyaHarfSayisi = 0;
    public float gecenSure = 0f;

    private List<string> toplananDogruHarfler = new List<string>();
    private bool oyunBitti = false;

    void Awake() { instance = this; }

    void Start()
    {
        if (bilgiEkrani != null)
        {
            bilgiEkrani.text = "Bulman Gereken Harfler:\n" + string.Join(", ", istenenHarfler);
        }
    }

    void Update()
    {
        // Oyun bitmediði sürece süreyi say
        if (!oyunBitti)
        {
            gecenSure += Time.deltaTime;
        }
    }

    public bool HarfToplandi(string harfKarakteri)
    {
        if (oyunBitti) return false;

        if (istenenHarfler.Contains(harfKarakteri))
        {
            if (toplananDogruHarfler.Contains(harfKarakteri))
            {
                kopyaHarfSayisi++;
                Debug.Log("[HATA] Zaten bulduðun bir harfi (" + harfKarakteri + ") tekrar aldýn! Bu bir kopya hatasý.");
            }
            else
            {
                dogruHarfSayisi++;
                toplananDogruHarfler.Add(harfKarakteri);

                if (dogruHarfSayisi >= istenenHarfler.Count)
                {
                    oyunBitti = true;
                    Debug.Log("[TEBRÝKLER] Ýstenilen kelimenin tüm harflerini baþarýyla topladýn!");
                    Debug.Log("--- BÖLÜM 3 ÝSTATÝSTÝKLERÝ ---");
                    Debug.Log("Geçen Süre: " + Mathf.RoundToInt(gecenSure) + " saniye");
                    Debug.Log("Doðru Harf Sayýsý: " + dogruHarfSayisi);
                    Debug.Log("Yanlýþ (Çeldirici) Harf Hatasý: " + yanlisHarfSayisi);
                    Debug.Log("Kopya Harf Hatasý: " + kopyaHarfSayisi);
                }
                else
                {
                    int kalanHedefHarf = istenenHarfler.Count - dogruHarfSayisi;
                    Debug.Log("[DOÐRU] Ýstenen harflerden birini buldun: " + harfKarakteri + ". Hedef kelimeyi tamamlamak için kalan harf: " + kalanHedefHarf);
                }
            }
            return true;
        }
        else
        {
            yanlisHarfSayisi++;
            Debug.Log("[YANLIÞ] Dikkat! Ýstenen kelimede olmayan çeldirici bir harf (" + harfKarakteri + ") aldýn.");
            return false;
        }
    }
}