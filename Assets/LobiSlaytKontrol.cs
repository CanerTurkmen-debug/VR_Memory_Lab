using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class LobiSlaytKontrol : MonoBehaviour
{
    [Header("Slayt Resimleri (PNG/JPG)")]
    public Texture[] slaytResimleri;

    [Header("Sahne Gecis Ayari")]
    public string sonrakiSahneAdi = "03_Video_Izle";

    private int guncelSlaytIndex = 0;
    private Material ekranMateryali;

    void Start()
    {
        Renderer rend = GetComponent<Renderer>();
        if (rend != null)
        {
            ekranMateryali = rend.material;
            if (slaytResimleri.Length > 0)
            {
                ekranMateryali.mainTexture = slaytResimleri[0];
            }
        }
    }

    void Update()
    {
        // SAÐ OK: Ýleri git
        if (Keyboard.current.rightArrowKey.wasPressedThisFrame)
        {
            if (guncelSlaytIndex < slaytResimleri.Length - 1)
            {
                guncelSlaytIndex++;
                GuncelleEkran();
            }
            else
            {
                // Son slayttayken sað oka basýlýrsa sahne deðiþir
                SahneyeGec();
            }
        }

        // SOL OK: Geri git
        if (Keyboard.current.leftArrowKey.wasPressedThisFrame)
        {
            if (guncelSlaytIndex > 0)
            {
                guncelSlaytIndex--;
                GuncelleEkran();
            }
        }
    }

    void GuncelleEkran()
    {
        ekranMateryali.mainTexture = slaytResimleri[guncelSlaytIndex];
        Debug.Log("Slayt No: " + (guncelSlaytIndex + 1));
    }

    void SahneyeGec()
    {
        SceneManager.LoadScene(sonrakiSahneAdi);
    }
}