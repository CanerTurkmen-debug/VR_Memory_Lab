using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class ZeminYonetici : MonoBehaviour
{
    [Header("Oyun Ayarlarý")]
    public float renkliKalmaSuresi = 5f; // Renklerin yanýk kalma süresi
    public float gizliKalmaSuresi = 5f;  // Eski renkte bekleme süresi
    public Transform baslangicNoktasi;
    public GameObject xrOrigin;
    public Color dogruRenk = Color.green;
    public Color yanlisRenk = Color.red;

    [Header("SADECE Havada Duran 25 Platform")]
    public List<GameObject> dogruPlatformlar;
    public List<GameObject> tumPlatformlar;

    private List<Color> orijinalRenkler = new List<Color>();
    private Coroutine aktifSistem; // Arka planda sayan süreyi aklýnda tutar

    void Start()
    {
        // 25 platformun orijinal rengini kaydet
        foreach (GameObject p in tumPlatformlar)
        {
            Renderer rend = p.GetComponentInChildren<Renderer>();
            if (rend != null)
            {
                orijinalRenkler.Add(rend.material.color);
            }
            else
            {
                orijinalRenkler.Add(Color.gray);
            }
        }

        // Oyunu ilk kez baþlat
        OyunuSifirla();
    }

    // Hem oyun baþlarken hem de yandýðýmýzda burasý çalýþacak
    public void OyunuSifirla()
    {
        // Eðer halihazýrda sayan bir döngü varsa onu durdur (Bug olmamasý için)
        if (aktifSistem != null)
        {
            StopCoroutine(aktifSistem);
        }

        // Sistemi (renkleri) baþtan baþlat
        aktifSistem = StartCoroutine(SistemiBaslat());
    }

    IEnumerator SistemiBaslat()
    {
        // Sonsuz döngü: Biz yanana veya oyunu kapatana kadar sürekli dönecek
        while (true)
        {
            // 1. AÞAMA: Renkleri yak
            for (int i = 0; i < tumPlatformlar.Count; i++)
            {
                Renderer rend = tumPlatformlar[i].GetComponentInChildren<Renderer>();
                if (rend != null)
                {
                    if (dogruPlatformlar.Contains(tumPlatformlar[i]))
                        rend.material.color = dogruRenk;
                    else
                        rend.material.color = yanlisRenk;
                }
            }

            // Renkler yanýkken bekle
            yield return new WaitForSeconds(renkliKalmaSuresi);

            // 2. AÞAMA: Süre bitince zeminleri eski orijinal rengine döndür
            for (int i = 0; i < tumPlatformlar.Count; i++)
            {
                Renderer rend = tumPlatformlar[i].GetComponentInChildren<Renderer>();
                if (rend != null)
                {
                    rend.material.color = orijinalRenkler[i];
                }
            }

            // Kapalýyken (orijinal renkteyken) bekle, süre bitince döngü baþa saracak
            yield return new WaitForSeconds(gizliKalmaSuresi);
        }
    }

    public void YanlisHamle()
    {
        // 1. Karakteri baþa ýþýnla
        CharacterController cc = xrOrigin.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false; // Iþýnlanýrken Unity itiraz etmesin diye anlýk kapatýyoruz

        xrOrigin.transform.position = baslangicNoktasi.position;

        if (cc != null) cc.enabled = true;

        // 2. Baþa döndüðümüz için DÖNGÜYÜ BAÞTAN BAÞLAT (Renkler hemen yansýn)
        OyunuSifirla();
    }
}