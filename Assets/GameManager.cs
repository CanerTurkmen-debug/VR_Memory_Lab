using UnityEngine;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public List<GameObject> objeler; // Obje_1'den Obje_6'ya kadar buraya sürükle
    public Transform portalMerkezi;  // Portalýn ortasýndaki boþ obje
    private int mevcutSira = 0;

    void Awake() { instance = this; }

    void Start()
    {
        // Baþlangýçta tüm objeleri gizle
        foreach (var obj in objeler) obj.SetActive(false);

        // Ýlk objeyi portala getir
        SonrakiObjeyiGetir();
    }

    public void ObjeYerlesti()
    {
        mevcutSira++;
        if (mevcutSira < objeler.Count)
        {
            Invoke("SonrakiObjeyiGetir", 1.5f); // 1.5 saniye sonra yenisi gelsin
        }
        else
        {
            Debug.Log("Tebrikler! Tüm bulmaca bitti.");
        }
    }

    void SonrakiObjeyiGetir()
    {
        objeler[mevcutSira].SetActive(true);
        objeler[mevcutSira].transform.position = portalMerkezi.position;
    }
}