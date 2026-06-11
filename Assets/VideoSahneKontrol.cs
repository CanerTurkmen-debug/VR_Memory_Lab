using UnityEngine;
using UnityEngine.Video;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class VideoSahneKontrol : MonoBehaviour
{
    private VideoPlayer videoPlayer;
    public string anaMenuSahneAdi = "01_Infografik"; // Baþa dönmek istediðin sahne

    void Start()
    {
        videoPlayer = GetComponent<VideoPlayer>();
    }

    void Update()
    {
        // Sað oka basarsan videoyu kapatýp baþa döner
        if (Keyboard.current.rightArrowKey.wasPressedThisFrame)
        {
            SceneManager.LoadScene(anaMenuSahneAdi);
        }
    }
}