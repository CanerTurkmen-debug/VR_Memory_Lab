using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections.Generic;

public class SinavSistemi : MonoBehaviour
{
    [System.Serializable]
    public class Soru
    {
        public string soruMetni;
        public string[] secenekler = new string[4];
        public int dogruCevapIndex; // 0, 1, 2, 3 hangisi doðru?
    }

    [Header("Paneller")]
    public GameObject soruPaneli;    // Sorularýn ve þýklarýn olduðu ana panel
    public GameObject sonucPaneli;   // Sýnav bitince açýlacak olan panel

    [Header("Sorular Listesi")]
    public List<Soru> sorular = new List<Soru>();

    [Header("UI Elemanlarý")]
    public TextMeshProUGUI soruText;        // Sorunun yazýldýðý yer
    public Button[] cevapButonlari;         // 4 tane cevap butonu
    public TextMeshProUGUI sonucText;       // Skoru yazdýracaðýmýz yer

    private int mevcutSoruIndex = 0;
    private int dogruSayisi = 0;
    private int yanlisSayisi = 0;
    private int bosSayisi = 0;

    void Start()
    {
        // Baþlangýç ayarlarý: Sorular açýk, sonuç kapalý
        if (soruPaneli != null) soruPaneli.SetActive(true);
        if (sonucPaneli != null) sonucPaneli.SetActive(false);

        SoruGoster();
    }

    void SoruGoster()
    {
        // Eðer hala sorulacak soru varsa
        if (mevcutSoruIndex < sorular.Count)
        {
            soruText.text = sorular[mevcutSoruIndex].soruMetni;

            for (int i = 0; i < cevapButonlari.Length; i++)
            {
                // Butonun içindeki metni güncelle
                cevapButonlari[i].GetComponentInChildren<TextMeshProUGUI>().text = sorular[mevcutSoruIndex].secenekler[i];

                int index = i; // Closure hatasý olmamasý için sabitliyoruz
                cevapButonlari[i].onClick.RemoveAllListeners();
                cevapButonlari[i].onClick.AddListener(() => CevapVer(index));
            }
        }
        else
        {
            // Sorular bitti, finale geç
            SinaviBitir();
        }
    }

    // Butonlara basýldýðýnda veya Boþ Býrak'a basýldýðýnda çalýþýr
    public void CevapVer(int secilenIndex)
    {
        if (secilenIndex == -1) // Boþ Býrakýldýysa
        {
            bosSayisi++;
        }
        else if (secilenIndex == sorular[mevcutSoruIndex].dogruCevapIndex)
        {
            dogruSayisi++;
        }
        else
        {
            yanlisSayisi++;
        }

        mevcutSoruIndex++;
        SoruGoster();
    }

    // Boþ Býrak butonu için Unity içinden çaðrýlacak fonksiyon
    public void BosBirak()
    {
        CevapVer(-1);
    }

    void SinaviBitir()
    {
        // Panelleri takas et
        if (soruPaneli != null) soruPaneli.SetActive(false);
        if (sonucPaneli != null) sonucPaneli.SetActive(true);

        // Skoru ekrana yazdýr
        if (sonucText != null)
        {
            sonucText.text = $"Sýnav Bitti!\n\nDoðru: {dogruSayisi}\nYanlýþ: {yanlisSayisi}\nBoþ: {bosSayisi}";
            sonucText.ForceMeshUpdate(); // Yazýyý ekranda yenilemeye zorla
        }
        else
        {
            Debug.LogError("Hata: SonucText objesi Inspector'dan baðlanmamýþ!");
        }
    }
}