using UnityEngine;

public class PcFareTutucu : MonoBehaviour
{
    private Rigidbody tutulanObje;
    private float zMesafe;

    void Update()
    {
        // Sol týka basýldýðýnda
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                // Sadece Rigidbody'si olan (fiziksel) objeleri tut
                Rigidbody rb = hit.collider.GetComponent<Rigidbody>();
                if (rb != null)
                {
                    tutulanObje = rb;
                    zMesafe = Camera.main.WorldToScreenPoint(tutulanObje.position).z;
                    tutulanObje.isKinematic = true; // Tutarken yerçekimi aþaðý çekmesin
                }
            }
        }

        // Sol týk basýlý tutulurken sürükle
        if (Input.GetMouseButton(0) && tutulanObje != null)
        {
            Vector3 farePoz = new Vector3(Input.mousePosition.x, Input.mousePosition.y, zMesafe);
            tutulanObje.MovePosition(Camera.main.ScreenToWorldPoint(farePoz));
        }

        // Sol týk býrakýldýðýnda
        if (Input.GetMouseButtonUp(0) && tutulanObje != null)
        {
            tutulanObje.isKinematic = false; // Býrakýnca yerçekimi geri gelsin
            tutulanObje = null;
        }
    }
}