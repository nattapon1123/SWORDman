using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class PlayerStats : MonoBehaviour
{
    public float maxHealth = 100f;
    public float health;

    public Slider healthBar; // ลาก Slider (Health Bar) มาวางใน Inspector

    private bool canTakeDamage = true;

    void Start()
    {
        health = maxHealth;

        if (healthBar != null)
        {
            // เซ็ตค่า Health Bar ให้สัมพันธ์กับค่า health จริง
            healthBar.minValue = 0f;
            healthBar.maxValue = 1f;
            healthBar.value = health / maxHealth;
        }
    }

    public void TakeDamage(float damage)
    {
        if (!canTakeDamage) return;

        health -= damage;

        // อัปเดต Health Bar
        if (healthBar != null)
        {
            healthBar.value = health / maxHealth;
        }

        if (health <= 0)
        {
            // ปิด Collider
            GetComponent<PolygonCollider2D>().enabled = false;

            // ปิดการควบคุม
            GetComponentInParent<GatherInput>().DisableControls();

            Debug.Log("Player is dead");

            // 🔥 เรียก Game Over ที่ GameManager
            if (GameManager.instance != null)
            {
                GameManager.instance.GameOver();
            }
        }

        StartCoroutine(DamagePrevention());
    }

    private IEnumerator DamagePrevention()
    {
        canTakeDamage = false;
        yield return new WaitForSeconds(0.15f);
        if (health > 0)
        {
            canTakeDamage = true;
        }
    }
}
