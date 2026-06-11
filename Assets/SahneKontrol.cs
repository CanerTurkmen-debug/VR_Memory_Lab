using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using UnityEngine.Video; // Video kontrolü için þart

public class SahneKontrol : MonoBehaviour
{
    [Header("Ayarlar")]
    public string sonrakiSahneAdi;
    public bool videoSahnesiMi = false;

    private VideoPlayer vp;

    void Start()
    {
        if (videoSahnesiMi)
        {
            vp = GetComponent<VideoPlayer>();
            if (vp != null)
            {
                // Video bitince 'OtomatikGec' fonksiyonunu çaðýr
                vp.loopPointReached += OtomatikGec;
            }
        }
    }

    void Update()
    {
        // Her sahnede Space ile bir sonrakine manuel geçebilirsin
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            SahneDegistir();
        }
    }

    void OtomatikGec(VideoPlayer source)
    {
        SahneDegistir();
    }

    public void SahneDegistir()
    {
        if (!string.IsNullOrEmpty(sonrakiSahneAdi))
        {
            SceneManager.LoadScene(sonrakiSahneAdi);
        }
        else
        {
            Debug.Log("Sonraki sahne adý girilmemiþ!");
        }
    }
}