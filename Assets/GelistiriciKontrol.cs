using UnityEngine;
using UnityEngine.InputSystem;

public class GelistiriciKontrol : MonoBehaviour
{
    [Header("Ayarlar")]
    public float yürümeHizi = 5f;
    public float bakisHizi = 2f;

    private float xRotation = 0f;
    private float yRotation = 0f;
    private Transform camTransform;

    void Start()
    {
        if (camTransform == null)
        {
            Camera anaKamera = GetComponentInChildren<Camera>();
            if (anaKamera != null)
            {
                camTransform = anaKamera.transform;
                camTransform.localPosition = new Vector3(0, camTransform.localPosition.y, 0);
            }
        }

        // Baþlangýçta mouse serbest (Objeleri tutabilmen için)
        Cursor.lockState = CursorLockMode.None;

        Vector3 rot = transform.rotation.eulerAngles;
        yRotation = rot.y;
        xRotation = 0f;
    }

    void Update()
    {
        var fare = Mouse.current;
        var klavye = Keyboard.current;

        if (fare == null || klavye == null) return;

        // --- 1. BAKIÞ KONTROLÜ (SADECE SAÐ TIK BASILIYKEN) ---
        if (fare.rightButton.isPressed)
        {
            // Sað týka basýldýðý an mouse'u gizle ve hapset
            Cursor.lockState = CursorLockMode.Locked;

            Vector2 mouseDelta = fare.delta.ReadValue();

            yRotation += mouseDelta.x * bakisHizi * 0.05f;
            xRotation -= mouseDelta.y * bakisHizi * 0.05f;
            xRotation = Mathf.Clamp(xRotation, -90f, 90f);

            transform.rotation = Quaternion.Euler(0, yRotation, 0);
            if (camTransform != null)
            {
                camTransform.localRotation = Quaternion.Euler(xRotation, 0, 0);
            }
        }
        else
        {
            // Sað týk býrakýldýðý an mouse imleci geri gelsin
            Cursor.lockState = CursorLockMode.None;
        }

        // --- 2. YÜRÜME ---
        Vector3 hareketYonu = Vector3.zero;

        if (klavye.wKey.isPressed) hareketYonu += transform.forward;
        if (klavye.sKey.isPressed) hareketYonu -= transform.forward;
        if (klavye.aKey.isPressed) hareketYonu -= transform.right;
        if (klavye.dKey.isPressed) hareketYonu += transform.right;

        hareketYonu.y = 0;

        if (hareketYonu.sqrMagnitude > 0.01f)
        {
            transform.position += hareketYonu.normalized * yürümeHizi * Time.deltaTime;
        }
    }
}