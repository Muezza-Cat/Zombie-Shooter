using UnityEngine;

public class EnemyUnit : MonoBehaviour, IDamageable
{
    [SerializeField] private HordeFormation hordeFormation;
    [HideInInspector] public Vector3 assignedPosition;

    private float health = 5;
    private float moveSpeed = 3f;
    



    private void Update()
    {
        UnitMovementHandler();
    }

    private void UnitMovementHandler()
    {
        //transform.position = Vector3.MoveTowards(transform.position, assignedPosition, Time.deltaTime * moveSpeed);
        transform.position += (assignedPosition - transform.position).normalized * moveSpeed * Time.deltaTime;
    }

    public void TakeDamage(float damageAmount)
    {
        health -= damageAmount; 
        if (health <= 0)
        {
            hordeFormation.units.Remove(this);
            Destroy(this.gameObject);
        }
    }
}
