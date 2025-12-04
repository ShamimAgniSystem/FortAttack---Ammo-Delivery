using System;
using TMPro;
using UnityEngine;

public class Fort : MonoBehaviour
{
    [SerializeField]
    private int _health = 100;
    
    [SerializeField]
    private TextMeshProUGUI healthText;
    
    public int Health=>_health;

    public event Action OnFortDamageTaken;
    public event Action OnFortDestroy;

    private void Update()
    {
        healthText.text = $"{_health}";
    }

    public void ApplyDamage(int damage)
    {
        _health -= damage;
        OnFortDamageTaken?.Invoke();
        if (_health <= 0)
            OnFortDestroy?.Invoke();
    }
}
