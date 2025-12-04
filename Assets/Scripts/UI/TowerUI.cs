using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TowerUI : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI text;
    [SerializeField]
    private Tower tower;
    
    
    private void Update()
    {
        text.text = $"{tower.CurrentAmmo}/{tower.MaxAmmo}";
    }
}
