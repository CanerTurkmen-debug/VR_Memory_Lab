using UnityEngine;

public class VRYercekim : MonoBehaviour
{
    private CharacterController karakter;

    void Start()
    {
        karakter = GetComponent<CharacterController>();
    }

    void Update()
    {
        // Hiçbir þart sormadan karakteri sürekli aþaðý basýyoruz.
        // Zemin katý olduðu için içinden geçemeyecek ve üstünde yürüyeceksin.
        karakter.Move(Vector3.down * 9.81f * Time.deltaTime);
    }
}