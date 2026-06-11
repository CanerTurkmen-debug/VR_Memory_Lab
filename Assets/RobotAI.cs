using UnityEngine;
using UnityEngine.Networking;
using System.Collections;
using TMPro; // Yazý ve Soru Kutusu için

public class RobotAI : MonoBehaviour
{
    [Header("Gemini API Ayarlarý")]
    public string apiKey = "AIzaSyB8DAN8POny3ud4cFa-0rZMHFZwwMfqpss";

    [Header("Baðlantýlar")]
    public TextMeshPro robotEkrani; // Cevabýn yazacaðý ekran
    public LevelVerisi aktifLevel;  // Veritabanýndan okuyacaðý level dosyasý
    public TMP_InputField soruKutusu; // OYUNCUNUN SORUYU YAZACAÐI YER

    // Butona basýldýðýnda bu çalýþacak
    public void SoruyuGonder()
    {
        // Kutu boþ deðilse gönder
        if (!string.IsNullOrEmpty(soruKutusu.text))
        {
            StartCoroutine(GeminiyeGonder(soruKutusu.text));
            soruKutusu.text = ""; // Gönderdikten sonra kutuyu temizle
        }
    }

    IEnumerator GeminiyeGonder(string soru)
    {
        robotEkrani.text = "Düþünüyorum...";

        string url = "https://generativelanguage.googleapis.com/v1beta/models/gemini-1.5-flash:generateContent?key=" + apiKey;

        string prompt = "Sen bu oyundaki rehber robotsun. Oyuncu þu an Level " + aktifLevel.levelNumarasi + " oynuyor. " +
                        "Bu levelin kurallarý ve senin bilmen gerekenler þunlar: " + aktifLevel.aiIcinGizliBilgi + ". " +
                        "Oyuncu sana þunu soruyor: " + soru + ". Lütfen oyuncuya kýsa, samimi ve bu bilgilere dayanarak yardýmcý ol.";

        string jsonVeri = "{\"contents\":[{\"parts\":[{\"text\":\"" + prompt + "\"}]}]}";

        UnityWebRequest request = new UnityWebRequest(url, "POST");
        byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(jsonVeri);
        request.uploadHandler = new UploadHandlerRaw(bodyRaw);
        request.downloadHandler = new DownloadHandlerBuffer();
        request.SetRequestHeader("Content-Type", "application/json");

        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.Success)
        {
            string cevap = request.downloadHandler.text;
            int baslangic = cevap.IndexOf("\"text\": \"") + 9;
            int bitis = cevap.IndexOf("\"", baslangic);

            robotEkrani.text = cevap.Substring(baslangic, bitis - baslangic).Replace("\\n", "\n");
        }
        else
        {
            robotEkrani.text = "Sinyal koptu! Ýnternetini kontrol et.";
        }
    }
}