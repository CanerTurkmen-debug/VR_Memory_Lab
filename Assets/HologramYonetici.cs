using UnityEngine;
using System.Collections;

public class HologramYonetici : MonoBehaviour
{
    [Header("Hologram Ayarlari")]
    public GameObject hologramGrup;
    public float gosterimSuresi = 5f;

    [Header("Eslesme Ayarlari")]
    public Transform[] gercekBirimler;
    public Transform[] hedefNoktalar;

    public float toleransMesafesi = 0.2f;

    private bool oyunBittiMi = false;

    public void SistemiBaslat()
    {
        StartCoroutine(HologramiGoster());
    }

    IEnumerator HologramiGoster()
    {
        hologramGrup.SetActive(true);
        yield return new WaitForSeconds(gosterimSuresi);
        hologramGrup.SetActive(false);
    }

    void Update()
    {
        if (oyunBittiMi) return;

        if (HologramDogruDizildiMi())
        {
            oyunBittiMi = true;
            LevelTamamlandi();
        }
    }

    bool HologramDogruDizildiMi()
    {
        if (gercekBirimler.Length == 0 || gercekBirimler.Length != hedefNoktalar.Length) return false;

        for (int i = 0; i < gercekBirimler.Length; i++)
        {
            if (Vector3.Distance(gercekBirimler[i].position, hedefNoktalar[i].position) > toleransMesafesi)
            {
                return false;
            }
        }
        return true;
    }

    void LevelTamamlandi()
    {
        hologramGrup.SetActive(true);
        Debug.Log("LEVEL GECILDI! Zafer!");
    }
}