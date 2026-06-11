using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using System.Collections.Generic;

public class DeneyKontrol : MonoBehaviour
{
    public Camera cam;
    private GameObject suruklenenObje;
    private Vector3 baslangicPos;
    private float zMesafe; // Ýleriden baþlama sorununu çözen derinlik ayarý
    private Vector3 fareBaslangicFarki;

    // Oyun baþýnda tüm objelerin "doðru" yerlerini aklýnda tutacak liste
    private Dictionary<GameObject, Vector3> dogruPozisyonlar = new Dictionary<GameObject, Vector3>();

    void Start()
    {
        // Oyun baþlar baþlamaz "Obje" etiketli her þeyin ilk (doðru) yerini kaydet
        GameObject[] tumObjeler = GameObject.FindGameObjectsWithTag("Obje");
        foreach (GameObject obj in tumObjeler)
        {
            dogruPozisyonlar.Add(obj, obj.transform.position);
        }
    }

    void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame) StartDrag();

        if (Mouse.current.leftButton.isPressed && suruklenenObje != null) ContinueDrag();

        if (Mouse.current.leftButton.wasReleasedThisFrame && suruklenenObje != null) EndDrag();
    }

    void StartDrag()
    {
        Vector2 mousePos = Mouse.current.position.ReadValue();
        Ray ray = cam.ScreenPointToRay(mousePos);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit))
        {
            if (hit.collider.CompareTag("Obje"))
            {
                suruklenenObje = hit.collider.gameObject;
                baslangicPos = suruklenenObje.transform.position; // Havadaki yerini kaydet

                if (suruklenenObje.GetComponent<Rigidbody>() != null)
                {
                    suruklenenObje.GetComponent<Rigidbody>().isKinematic = true;
                }

                // Ýleriden baþlama sorununu çözen kýsým: Objenin kameraya olan gerçek uzaklýðýný al
                zMesafe = cam.WorldToScreenPoint(suruklenenObje.transform.position).z;
                fareBaslangicFarki = suruklenenObje.transform.position - cam.ScreenToWorldPoint(new Vector3(mousePos.x, mousePos.y, zMesafe));
            }
        }
    }

    void ContinueDrag()
    {
        // Objeyi farenin tam ucunda, mesafeyi bozmadan tut
        Vector2 mousePos = Mouse.current.position.ReadValue();
        Vector3 yeniPos = cam.ScreenToWorldPoint(new Vector3(mousePos.x, mousePos.y, zMesafe)) + fareBaslangicFarki;
        suruklenenObje.transform.position = yeniPos;
    }

    void EndDrag()
    {
        if (dogruPozisyonlar.ContainsKey(suruklenenObje))
        {
            Vector3 dogruYer = dogruPozisyonlar[suruklenenObje];

            // X ve Z eksenindeki uzaklýða bakýyoruz (Manyetik alan geniþliði)
            float yatayMesafe = Vector2.Distance(new Vector2(suruklenenObje.transform.position.x, suruklenenObje.transform.position.z), new Vector2(dogruYer.x, dogruYer.z));

            // Eðer doðru yerine 1 metreden daha yakýnsa (mýknatýs gibi çeker)
            if (yatayMesafe < 1.0f)
            {
                // DOÐRU YER
                suruklenenObje.transform.position = dogruYer; // Mýknatýs gibi tam yerine yapýþ
                StartCoroutine(BlinkEffect(suruklenenObje, Color.green));

                if (suruklenenObje.GetComponent<Rigidbody>() != null)
                {
                    suruklenenObje.GetComponent<Rigidbody>().isKinematic = false;
                    suruklenenObje.GetComponent<Rigidbody>().useGravity = true;
                }

                // Doðru bilindiði için etiketini temizle, bir daha sürüklenmesin
                suruklenenObje.tag = "Untagged";
            }
            else
            {
                // YANLIÞ YER
                StartCoroutine(BlinkEffect(suruklenenObje, Color.red));
                suruklenenObje.transform.position = baslangicPos; // Havaya geri uç
            }
        }

        suruklenenObje = null;
    }

    IEnumerator BlinkEffect(GameObject obj, Color blinkColor)
    {
        Renderer rend = obj.GetComponent<Renderer>();
        if (rend == null) yield break;

        Color originalColor = rend.material.color;
        rend.material.color = blinkColor;
        yield return new WaitForSeconds(0.2f);
        rend.material.color = originalColor;
        yield return new WaitForSeconds(0.2f);
        rend.material.color = blinkColor;
        yield return new WaitForSeconds(0.2f);
        rend.material.color = originalColor;
    }
}