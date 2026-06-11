using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class VRFizikselHareket : MonoBehaviour
{
    public CharacterController karakter;
    public GameObject kamera;
    public float yürümeHizi = 2.0f;

    // Joystick verilerini almak için (XRI sistemine baðlý)
    public ActionBasedContinuousMoveProvider moveProvider;

    void Update()
    {
        // Karakterin boyunu ve merkezini her zaman kameraya göre güncelle
        // Böylece gerçekte eðilsen bile fiziksel gövden seninle gelir
        float kafaYuksekligi = kamera.transform.localPosition.y;
        karakter.height = kafaYuksekligi;
        karakter.center = new Vector3(kamera.transform.localPosition.x, kafaYuksekligi / 2, kamera.transform.localPosition.z);

        // Eðer hala içinden geçiyorsan, Move Provider'ý devre dýþý býrakýp 
        // hareketi direkt buradan karakter kontrolcüyle yaptýrabiliriz.
    }
}