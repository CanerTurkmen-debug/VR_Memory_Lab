using UnityEngine;
using UnityEngine.Video;

public class VideoBitinceYokEt : MonoBehaviour
{
    private VideoPlayer vp;

    void Start()
    {
        vp = GetComponent<VideoPlayer>();
        // Video bittiðinde çalýþacak fonksiyonu baðlýyoruz
        vp.loopPointReached += VideoyuKapat;
    }

    void VideoyuKapat(VideoPlayer source)
    {
        // Video bittiðinde objeyi deaktif et (yok olsun)
        gameObject.SetActive(false);
        Debug.Log("Video bitti, yol açýldý!");
    }
}