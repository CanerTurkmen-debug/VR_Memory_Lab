using UnityEngine;

public class ZeminDedektor : MonoBehaviour
{
    private CharacterController cc;

    private void Start()
    {
        cc = GetComponent<CharacterController>();
    }

    private void Update()
    {
        if (cc != null)
        {
            // Unity'nin kendi saf yerçekimi motoru. Meta'nýn ayarlarýný ezip geçer.
            cc.SimpleMove(Vector3.zero);
        }
    }

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        // Eski kodunla ayný, zemin kontrolü yapýyor
        ZeminDokunma zemin = hit.gameObject.GetComponentInParent<ZeminDokunma>();

        if (zemin != null && !zemin.guvenliMi)
        {
            zemin.yonetici.YanlisHamle();
        }
    }
}