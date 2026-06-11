using UnityEngine;
using UnityEngine.AI;
using TMPro;
using UnityEngine.XR.Interaction.Toolkit;

public class RobotZekasi : MonoBehaviour
{
    public static RobotZekasi instance;

    [Header("Takip Ayarlarý")]
    public Transform oyuncu;
    public float takipBaslatMesafe = 5f;
    public float durmaMesafesi = 2f;

    [Header("UI Paneli (Buralarý Ben Baðlayacaðým)")]
    public GameObject soruPaneli;
    public TMP_InputField soruAlani;
    public TextMeshProUGUI cevapYazisi;

    private NavMeshAgent agent;
    private Animator anim;
    private XRSimpleInteractable interactable;

    void Awake() { instance = this; }

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        anim = GetComponent<Animator>();
        interactable = GetComponent<XRSimpleInteractable>();

        // Robota týklandýðýnda paneli açar
        if (interactable != null)
            interactable.selectEntered.AddListener(x => PaneliAc());

        if (soruPaneli != null) soruPaneli.SetActive(false);

        // Robotun durma mesafesini ayarla
        if (agent != null) agent.stoppingDistance = durmaMesafesi;
    }

    void Update()
    {
        if (oyuncu == null || agent == null) return;

        float mesafe = Vector3.Distance(transform.position, oyuncu.position);

        // Takip Mantýðý
        if (mesafe > takipBaslatMesafe)
        {
            agent.SetDestination(oyuncu.position);
        }

        // Animasyon Mantýðý (Parametre ismini ben senin yerine "speed" olarak deniyorum)
        if (anim != null)
        {
            // Robotun anlýk hýzýný animatöre gönderir
            float anlikHiz = agent.velocity.magnitude;
            anim.SetFloat("speed", anlikHiz);
            // Eðer senin animatöründe 'moving' varsa alttakini aktif et:
            // anim.SetBool("moving", anlikHiz > 0.1f);
        }

        // Oyuncuya Bakma (Sadece dururken)
        if (mesafe <= durmaMesafesi + 0.5f)
        {
            Vector3 bakisYonu = new Vector3(oyuncu.position.x, transform.position.y, oyuncu.position.z);
            transform.LookAt(bakisYonu);
        }
    }

    public void PaneliAc()
    {
        if (soruPaneli != null) soruPaneli.SetActive(true);
        if (cevapYazisi != null) cevapYazisi.text = "Sana nasýl yardýmcý olabilirim kral?";
    }

    public void SoruSor()
    {
        if (soruAlani == null || cevapYazisi == null) return;

        string soru = soruAlani.text.ToLower();

        if (soru.Contains("nasýlsýn")) cevapYazisi.text = "Caner Türkmen beni o kadar iyi kodlamýþ ki, bomba gibiyim!";
        else if (soru.Contains("yardým") || soru.Contains("tüyo")) cevapYazisi.text = "Labirentteki 14 harfi bul, yanlýþlara basma. Yolun sonu yakýn!";
        else if (soru.Contains("kim") || soru.Contains("yapýcý")) cevapYazisi.text = "Ben senin asistanýným, beni sen yarattýn!";
        else cevapYazisi.text = "Bu soruyu veri tabanýmda bulamadým ama öðrenmeye çalýþýyorum.";

        soruAlani.text = "";
    }

    public void PaneliKapat() { if (soruPaneli != null) soruPaneli.SetActive(false); }
}