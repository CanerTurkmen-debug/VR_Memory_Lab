    using UnityEngine;
    using UnityEngine.InputSystem;
    using System.Collections;
    using System.Collections.Generic;

    public class HafizaSistemi : MonoBehaviour
    {
        [Header("Oda 1 Objeleri")]
        public List<GameObject> oda1Objeleri;

        [Header("Oda 2 Objeleri")]
        public List<GameObject> oda2Objeleri;

        [Header("Oda 3 Objeleri")]
        public List<GameObject> oda3Objeleri;

        [Header("Siyah Ekran (Hiyerarþiden sürükle)")]
        public GameObject siyahEkranPaneli;
        private CanvasGroup siyahEkran;

        public float kararmaSuresi = 1.0f;
        public float havayaKaldirmaYuksekligi = 0.5f;

        private int kacinciOdadayiz = 1;

        void Start()
        {
            if (siyahEkranPaneli != null)
            {
                siyahEkran = siyahEkranPaneli.GetComponent<CanvasGroup>();
                if (siyahEkran == null)
                {
                    siyahEkran = siyahEkranPaneli.AddComponent<CanvasGroup>();
                }
                // Oyun baþýnda ekraný saydam yapýp kapatalým ki týklamalarý engellemesin
                siyahEkran.alpha = 0;
                siyahEkranPaneli.SetActive(false);
            }
        }

        void Update()
        {
            if (Keyboard.current.digit1Key.wasPressedThisFrame)
            {
                if (kacinciOdadayiz == 1) StartCoroutine(SistemiCalistir(oda1Objeleri));
                else if (kacinciOdadayiz == 2) StartCoroutine(SistemiCalistir(oda2Objeleri));
                else if (kacinciOdadayiz == 3) StartCoroutine(SistemiCalistir(oda3Objeleri));
                else Debug.Log("Tüm odalar bitti.");
            }
        }

        IEnumerator SistemiCalistir(List<GameObject> aktifOdaObjeleri)
        {
            // 1. Önce ekraný karart (Bu bitene kadar bekle)
            yield return StartCoroutine(EkraniDegistir(1, kararmaSuresi));

            // 2. Ekran tam siyah olunca objeleri ayarla
            OdayiHazirla(aktifOdaObjeleri);

            // 3. Karanlýkta biraz bekle
            yield return new WaitForSeconds(0.5f);

            // 4. Sonra ekraný geri aç
            yield return StartCoroutine(EkraniDegistir(0, kararmaSuresi));

            kacinciOdadayiz++;
        }

        void OdayiHazirla(List<GameObject> objeler)
        {
            if (objeler.Count < 2) return;

            int i = Random.Range(0, objeler.Count);
            int j = Random.Range(0, objeler.Count);
            while (j == i) j = Random.Range(0, objeler.Count);

            Vector3 geciciPos = objeler[i].transform.position;
            objeler[i].transform.position = objeler[j].transform.position;
            objeler[j].transform.position = geciciPos;

            foreach (GameObject obj in objeler)
            {
                if (obj != null)
                {
                    obj.transform.position = new Vector3(obj.transform.position.x, obj.transform.position.y + havayaKaldirmaYuksekligi, obj.transform.position.z);

                    Rigidbody rb = obj.GetComponent<Rigidbody>();
                    if (rb != null)
                    {
                        rb.useGravity = false;
                        rb.isKinematic = true;
                    }
                }
            }
        }

        IEnumerator EkraniDegistir(float hedefAlpha, float sure)
        {
            if (siyahEkran == null) yield break;

            // Kararmaya baþlarken paneli mecburen görünür yapýyoruz
            siyahEkranPaneli.SetActive(true);

            float baslangicAlpha = siyahEkran.alpha;
            float zaman = 0;
            while (zaman < sure)
            {
                zaman += Time.deltaTime;
                siyahEkran.alpha = Mathf.Lerp(baslangicAlpha, hedefAlpha, zaman / sure);
                yield return null;
            }
            siyahEkran.alpha = hedefAlpha;

            // Ekran tamamen açýldýðýnda týklamalarý engellemesin diye kapatýyoruz
            if (hedefAlpha == 0)
            {
                siyahEkranPaneli.SetActive(false);
            }
        }
    }