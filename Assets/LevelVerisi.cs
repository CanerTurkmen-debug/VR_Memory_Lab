using UnityEngine;

[CreateAssetMenu(fileName = "YeniLevel", menuName = "Oyun/Level Verisi")]
public class LevelVerisi : ScriptableObject
{
    public int levelNumarasi;

    [TextArea(5, 10)]
    public string aiIcinGizliBilgi; // Robotun bu level hakkýnda bileceði þeyler (örn: "Doðru yol saðdan baþlýyor")
}