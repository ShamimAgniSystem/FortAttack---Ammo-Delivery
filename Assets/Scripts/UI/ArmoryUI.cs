using UnityEngine;
using UnityEngine.UI;

public class ArmoryUI : MonoBehaviour
{
    [SerializeField]
    private GameObject container;
    [SerializeField]
    private Image ammoProgressBar;
    [SerializeField] private Gradient progressBarColor;
    [SerializeField]
    private Armory armory;


    private void Update()
    {
        container.SetActive(armory.IsCollecting);
        ammoProgressBar.fillAmount = armory.CollectTimer / armory.CollectionDuration;
        ammoProgressBar.color = progressBarColor.Evaluate(ammoProgressBar.fillAmount);
    }
}