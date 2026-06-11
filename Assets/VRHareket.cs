using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.InputSystem;

public class VRHareket : MonoBehaviour
{
    public InputActionProperty hareketInput; // Sol Joystick
    public float hiz = 2.0f;
    private CharacterController karakter;
    private Transform kameraTransform;

    void Start()
    {
        karakter = GetComponent<CharacterController>();
        kameraTransform = Camera.main.transform;
    }

    void Update()
    {
        // Joystick verisini al
        Vector2 input = hareketInput.action.ReadValue<Vector2>();

        if (input.magnitude > 0.1f)
        {
            // Baktýðýn yöne göre yönü belirle
            Vector3 yon = new Vector3(input.x, 0, input.y);
            yon = kameraTransform.TransformDirection(yon);
            yon.y = 0; // Yere basmaya devam et

            karakter.Move(yon.normalized * hiz * Time.deltaTime);
        }
    }
}