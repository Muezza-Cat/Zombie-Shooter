using UnityEngine;

public interface IDamageable
{
    public void TakeDamage(float damageAmount); //By default the access modifier is public;
    public Vector3 GetPosition() 
    {
        return Vector3.zero;
    }
}
