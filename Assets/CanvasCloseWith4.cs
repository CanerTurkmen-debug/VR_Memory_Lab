using UnityEngine;
using UnityEngine.InputSystem;

public class CanvasToggleWith4 : MonoBehaviour
{
    [Header("Açýlýp/Kapanacak Canvas Objesi")]
    public GameObject hedefCanvas;

    void Update()
    {
        // Klavyeden 4 tuþuna basýldýðýnda
        if (Keyboard.current != null && Keyboard.current.digit4Key.wasPressedThisFrame)
        {
            if (hedefCanvas != null)
            {
                // SÝHÝRLÝ SATIR BURASI: Obje açýksa kapatýr, kapalýysa açar
                hedefCanvas.SetActive(!hedefCanvas.activeSelf);
            }
        }
    }
}