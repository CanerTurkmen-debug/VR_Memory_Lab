using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit;
using System.Collections;

public class LabirentHarf : MonoBehaviour
{
    public string harfKarakteri = "A";

    private bool alindiMi = false;
    private XRBaseInteractable interactable;
    private Renderer harfRenderer;
    private Color orjinalRenk;

    void Start()
    {
        interactable = GetComponent<XRBaseInteractable>();
        harfRenderer = GetComponent<Renderer>();

        if (harfRenderer != null)
        {
            orjinalRenk = harfRenderer.material.color;
        }

        if (interactable != null)
        {
            interactable.selectEntered.AddListener(x => CantaVeKontrol());
        }
    }

    void Update()
    {
        if (alindiMi) return;

        var fare = Mouse.current;
        if (fare != null && Camera.main != null && fare.leftButton.wasPressedThisFrame)
        {
            Ray lazer = Camera.main.ScreenPointToRay(fare.position.ReadValue());
            if (Physics.Raycast(lazer, out RaycastHit carpanObje))
            {
                if (carpanObje.collider.gameObject == gameObject)
                {
                    CantaVeKontrol();
                }
            }
        }
    }

    public void CantaVeKontrol()
    {
        if (alindiMi) return;
        alindiMi = true;

        if (Level3Yonetici.instance != null)
        {
            bool dogruMu = Level3Yonetici.instance.HarfToplandi(harfKarakteri);

            if (dogruMu)
            {
                gameObject.SetActive(false);
            }
            else
            {
                StartCoroutine(KirmiziYanipSon());
            }
        }
    }

    IEnumerator KirmiziYanipSon()
    {
        if (harfRenderer != null)
        {
            harfRenderer.material.color = Color.red;
            yield return new WaitForSeconds(0.2f);
            harfRenderer.material.color = orjinalRenk;
            yield return new WaitForSeconds(0.2f);

            harfRenderer.material.color = Color.red;
            yield return new WaitForSeconds(0.2f);
            harfRenderer.material.color = orjinalRenk;
        }

        gameObject.SetActive(false);
    }
}