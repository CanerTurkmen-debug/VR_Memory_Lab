using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class Level2Manager : MonoBehaviour
{
    public XRSocketInteractor lSeklininYuvasi;
    public GameObject tSekli;
    public GameObject tSeklininYuvasi;

    void Start()
    {
        // Yuva dolduðunda SekilYerlesti fonksiyonunu çalýþtýrýr
        lSeklininYuvasi.selectEntered.AddListener(SekilYerlesti);
    }

    public void SekilYerlesti(SelectEnterEventArgs args)
    {
        // Yuvaya oturan ilk þekli ve yuvasýný gizle
        args.interactableObject.transform.gameObject.SetActive(false);
        lSeklininYuvasi.gameObject.SetActive(false);

        // Ýkinci þekli ve yuvasýný görünür yap
        tSekli.SetActive(true);
        tSeklininYuvasi.SetActive(true);
    }
}