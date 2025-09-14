using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthUI : MonoBehaviour
{
    public Slider healthBar; // ลาก Slider มาที่นี่
    public PlayerStats playerStats; // ลาก PlayerStats มาที่นี่

    void Start()
    {
        // เริ่มต้นให้ค่า HealthBar เต็ม
        healthBar.maxValue = playerStats.maxHealth;
        healthBar.value = playerStats.health;
    }

    void Update()
    {
        // อัปเดตค่า HealthBar ทุกเฟรม
        healthBar.value = playerStats.health;
    }
}
