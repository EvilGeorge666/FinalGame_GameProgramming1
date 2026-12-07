using UnityEngine;

public class StationaryEnemy : Enemy
{
    private Shooter shooter;

    protected override void Start()
    {
        shooter = gameObject.GetComponent<Shooter>();
        base.Start();
    }
    protected override void Idle()
    {
        speed = 0;
    }
    protected override void Chasing()
    {
        speed = 0;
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
            shooter.Shoot(Quaternion.FromToRotation(Vector2.up, new Vector2(0,1)));
            shooter.Shoot(Quaternion.FromToRotation(Vector2.up, new Vector2(0, -1)));
            shooter.Shoot(Quaternion.FromToRotation(Vector2.up, new Vector2(1, 0)));
            shooter.Shoot(Quaternion.FromToRotation(Vector2.up, new Vector2(-1, 0)));
            attackCoolDownTimer = attackCoolDown;
        }
    }

}
