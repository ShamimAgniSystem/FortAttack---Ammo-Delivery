using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerUI : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI text;
    [SerializeField]
    private Armory armory;
    
    
    private void Update()
    {
        text.text = $"Ammo In Bag {armory.CurrentCarry}/{armory.MaxCarry}";
    }
}
