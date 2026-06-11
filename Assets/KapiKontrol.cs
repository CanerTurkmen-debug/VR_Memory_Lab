using UnityEngine;
using System.Collections;

public class KapiKontrol : MonoBehaviour
{
    public Transform solKapi;
    public Transform sagKapi;

    public float acilmaMiktari = 1.5f;
    public float hiz = 3f;
    public float algilamaMesafesi = 3f;

    private Vector3 solKapaliPozisyon;
    private Vector3 sagKapaliPozisyon;
    private Vector3 solAcikPozisyon;
    private Vector3 sagAcikPozisyon;

    private bool islemDevamEdiyor = false;
    private Transform oyuncuKamera;

    void Start()
    {
        solKapaliPozisyon = solKapi.localPosition;
        sagKapaliPozisyon = sagKapi.localPosition;

        solAcikPozisyon = solKapaliPozisyon + new Vector3(0, 0, -acilmaMiktari);
        sagAcikPozisyon = sagKapaliPozisyon + new Vector3(0, 0, acilmaMiktari);

        if (Camera.main != null)
        {
            oyuncuKamera = Camera.main.transform;
        }
    }

    void Update()
    {
        if (oyuncuKamera == null) return;

        // Ýki kapýnýn tam orta noktasýný bulup mesafeyi oradan ölçüyoruz
        Vector3 kapiMerkezi = (solKapi.position + sagKapi.position) / 2f;
        float mesafe = Vector3.Distance(kapiMerkezi, oyuncuKamera.position);

        if (mesafe <= algilamaMesafesi && !islemDevamEdiyor)
        {
            StartCoroutine(KapiyiAcBekleKapat());
        }
    }

    IEnumerator KapiyiAcBekleKapat()
    {
        islemDevamEdiyor = true;

        while (Vector3.Distance(solKapi.localPosition, solAcikPozisyon) > 0.01f)
        {
            solKapi.localPosition = Vector3.Lerp(solKapi.localPosition, solAcikPozisyon, Time.deltaTime * hiz);
            sagKapi.localPosition = Vector3.Lerp(sagKapi.localPosition, sagAcikPozisyon, Time.deltaTime * hiz);
            yield return null;
        }
        solKapi.localPosition = solAcikPozisyon;
        sagKapi.localPosition = sagAcikPozisyon;

        yield return new WaitForSeconds(3.0f);

        while (Vector3.Distance(solKapi.localPosition, solKapaliPozisyon) > 0.01f)
        {
            solKapi.localPosition = Vector3.Lerp(solKapi.localPosition, solKapaliPozisyon, Time.deltaTime * hiz);
            sagKapi.localPosition = Vector3.Lerp(sagKapi.localPosition, sagKapaliPozisyon, Time.deltaTime * hiz);
            yield return null;
        }
        solKapi.localPosition = solKapaliPozisyon;
        sagKapi.localPosition = sagKapaliPozisyon;

        islemDevamEdiyor = false;
    }
}