using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit;

public class FareyleTasi : MonoBehaviour
{
    private bool tutuluyorMu = false;
    private bool yerlestiMi = false;
    private float mesafe;

    [Header("Mýknatýs Ayarlarý")]
    public string hedefTag;
    private Transform yakindakiHedef = null;

    [Header("Dönüþ Ayarlarý")]
    public float donmeHizi = 150f;
    public InputActionProperty vrJoystickSag; // Sað el X ve Z için
    public InputActionProperty vrJoystickSol; // Sol el Y için

    [Header("Görsel Ayarlar")]
    private MeshRenderer meshRenderer;
    private Color orijinalRenk;
    private XRGrabInteractable grabInteractable;

    void Start()
    {
        meshRenderer = GetComponent<MeshRenderer>();
        if (meshRenderer != null) orijinalRenk = meshRenderer.material.color;

        grabInteractable = GetComponent<XRGrabInteractable>();

        // VR'da objeyi elden býrakýnca mýknatýs çalýþsýn
        if (grabInteractable != null)
        {
            grabInteractable.selectExited.AddListener(x => SnapKontrol());
        }
    }

    void Update()
    {
        if (yerlestiMi) return;

        var fare = Mouse.current;
        var klavye = Keyboard.current;

        // --- 1. PC KONTROLLERÝ (MOUSE VE KLAVYE) ---
        if (fare != null && klavye != null && Camera.main != null)
        {
            if (fare.leftButton.wasPressedThisFrame)
            {
                Ray lazer = Camera.main.ScreenPointToRay(fare.position.ReadValue());
                if (Physics.Raycast(lazer, out RaycastHit carpanObje))
                {
                    if (carpanObje.collider.gameObject == gameObject)
                    {
                        tutuluyorMu = true;
                        mesafe = carpanObje.distance;
                    }
                }
            }

            if (fare.leftButton.wasReleasedThisFrame && tutuluyorMu)
            {
                tutuluyorMu = false;
                SnapKontrol();
            }

            if (tutuluyorMu)
            {
                Ray lazer = Camera.main.ScreenPointToRay(fare.position.ReadValue());
                transform.position = lazer.GetPoint(mesafe);

                // PC için 3 Eksen Döndürme
                if (klavye.rKey.isPressed) transform.Rotate(Vector3.right * donmeHizi * Time.deltaTime, Space.Self);   // X Ekseni (Takla)
                if (klavye.tKey.isPressed) transform.Rotate(Vector3.forward * donmeHizi * Time.deltaTime, Space.Self); // Z Ekseni (Tekerlek)
                if (klavye.yKey.isPressed) transform.Rotate(Vector3.up * donmeHizi * Time.deltaTime, Space.Self);      // Y Ekseni (Fýrýldak)
            }
        }

        // --- 2. VR KONTROLLERÝ (ÇÝFT JOYSTICK ÝLE 3 EKSEN) ---
        // Obje VR eliyle tutuluyorsa:
        if (grabInteractable != null && grabInteractable.isSelected)
        {
            Vector2 sagAnalog = vrJoystickSag.action.ReadValue<Vector2>();
            Vector2 solAnalog = vrJoystickSol.action.ReadValue<Vector2>();

            // SAÐ JOYSTICK (X ve Z Eksenleri)
            if (sagAnalog.magnitude > 0.1f)
            {
                transform.Rotate(Vector3.right * sagAnalog.y * donmeHizi * Time.deltaTime, Space.Self); // Yukarý/Aþaðý
                transform.Rotate(Vector3.forward * -sagAnalog.x * donmeHizi * Time.deltaTime, Space.Self); // Saða/Sola
            }

            // SOL JOYSTICK (Y Ekseni)
            if (Mathf.Abs(solAnalog.x) > 0.1f)
            {
                transform.Rotate(Vector3.up * -solAnalog.x * donmeHizi * Time.deltaTime, Space.Self); // Sadece Saða/Sola
            }
        }
    }

    public void SnapKontrol()
    {
        if (yakindakiHedef != null)
        {
            float aciFarki = Quaternion.Angle(transform.rotation, yakindakiHedef.rotation);
            if (aciFarki < 30f)
            {
                transform.position = yakindakiHedef.position;
                transform.rotation = yakindakiHedef.rotation;
                yerlestiMi = true;
                StartCoroutine(BasariEfekti());
                if (GameManager.instance != null) GameManager.instance.ObjeYerlesti();
            }
        }
    }

    System.Collections.IEnumerator BasariEfekti()
    {
        for (int i = 0; i < 3; i++)
        {
            meshRenderer.material.color = Color.green;
            yield return new WaitForSeconds(0.2f);
            meshRenderer.material.color = orijinalRenk;
            yield return new WaitForSeconds(0.2f);
        }
        meshRenderer.material.color = Color.green;
    }

    private void OnTriggerEnter(Collider other) { if (other.CompareTag(hedefTag)) yakindakiHedef = other.transform; }
    private void OnTriggerExit(Collider other) { if (other.CompareTag(hedefTag)) yakindakiHedef = null; }
}