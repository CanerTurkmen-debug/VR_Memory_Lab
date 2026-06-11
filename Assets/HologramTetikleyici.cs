using UnityEngine;

public class HologramTetikleyici : MonoBehaviour
{
    public HologramYonetici yonetici;
    private bool calistiMi = false;

    private void OnTriggerEnter(Collider other)
    {
        // Karakter içine girdiðinde ve sistem daha önce çalýþmadýysa
        if (!calistiMi)
        {
            yonetici.SistemiBaslat();
            calistiMi = true; // Sadece 1 kere çalýþsýn ki sürekli yanýp sönmesin
        }
    }
}