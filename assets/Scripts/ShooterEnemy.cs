using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class ShooterEnemy : Enemy
{
    private Shooter shooter;

    protected override void Start()
    {
        shooter = gameObject.GetComponent<Shooter>();
        base.Start();
    }
    protected override void Attacking()
    {
        speed = 0;
        if (attackCoolDownTimer > 0)
        {
            attackCoolDownTimer -= Time.deltaTime;
        }
        else
        {
            Vector3 shootDirection = attackTarget.position - transform.position;
            //Quaternion shootRotation = Quaternion.L(shootDirection)
            Quaternion shootRotation = Quaternion.LookRotation(Vector3.forward, shootDirection);;
            shooter.Shoot(shootRotation);
            attackCoolDownTimer = attackCoolDown;
        }
    }
}
