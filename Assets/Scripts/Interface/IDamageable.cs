using UnityEngine;

public interface IDamageable
{
    public void TakeDamage(float damageAmount);
    public void Death(bool isEnemyKilled) { } //For units
    public void Death() { } //For player and barrel

    public Vector3 GetPosition();

    
    public void FreezeUnitMovement(float freezeTime, Vector3 knockbackDirection, Vector3 explosivePosition, float explosionRange) 
    {
        //freezeTime = how long you freeze;
        //knockbackDirection = where the explosion pushes you;
        //explosivePosition = position of the bomb;
        //ExplosionRange = upto how far the explosion damages you;
    }
    public void ApplyKnockbackForce() { }
}
