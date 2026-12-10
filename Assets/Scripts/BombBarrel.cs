using UnityEngine;

public class BombBarrel : MonoBehaviour, IDamageable
{
    private float health = 5;
    public void TakeDamage(float damageAmount)
    {
        health -= damageAmount;
        Debug.Log("Bomb Barrel Remaining HP: " +  health);
        if (health > 0f) return;
        Destroy(this.gameObject);
    }
}
