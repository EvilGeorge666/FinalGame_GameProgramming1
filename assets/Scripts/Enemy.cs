using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public enum EnemyState
{
    Idle, Chasing, Attacking
}
public class Enemy : Sprite
{
    public EnemyState state = EnemyState.Idle;

    public float attackCoolDown;
    public float attackCoolDownTimer;
    public float targetDistance;
    public Transform attackTarget;

    private float moveDuration;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected override void Start()
    {
        base.Start();
    }

    // Update is called once per frame
    protected override void Update()
    {
        if (GameStateManager.state == GameState.Playing)
        {
            UpdateState();
            base.Update();
        }
    }

    protected virtual void Idle()
    {
        speed = maxSpeed;
        if (moveDuration <= 0)
        {
            RandomizeDirection();
        }
        else
        {
            //count down timer
            moveDuration -= Time.deltaTime;
        }
    }
    
    protected virtual void Chasing()
    {
        Vector3 desiredPosition = attackTarget.position;
        //float dis = Vector2.Distance(transform.position, desiredPosition);
        /*
        transform.position = Vector3.Lerp(
            transform.position,
            desiredPosition,
            speed * Time.deltaTime
        );
        */
        speed = maxSpeed;
        if (attackTarget != null && Vector3.Distance(transform.position, attackTarget.position) > targetDistance)
        {
            transform.position = Vector2.MoveTowards(transform.position, desiredPosition, speed * Time.deltaTime);
        }
    }

    protected virtual void Attacking()
    {
        speed = 0;
        if (attackCoolDownTimer > 0)
        {
            attackCoolDownTimer -= Time.deltaTime;
        }
        else
        {
            Player player = attackTarget.gameObject.GetComponent<Player>();
            player.TakeDamage(damage);
            attackCoolDownTimer = attackCoolDown;
        }
    }

    protected virtual void UpdateState()
    {
        switch(state)
        {
            case EnemyState.Idle:
                Idle();
                break;
            case EnemyState.Chasing:
                Chasing();
                break;
            case EnemyState.Attacking:
                Attacking(); 
                break;
        }
    }
    private void RandomizeDirection()
    {
        //Set random move duration
        moveDuration = Random.Range(1, 10);
        //random direction
        int randDirection = Random.Range(0, 4);
        switch (randDirection)
        {
            case 0:
                direction = Vector3.down;
                break;
            case 1:
                direction = Vector3.up;
                break;
            case 2:
                direction = Vector3.left;
                break;
            case 3:
                direction = Vector3.right;
                break;
            default:
                direction = Vector3.zero;
                break;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.tag == "Wall")
        {
            //RandomizeDirection();
            direction *= -1;
        }
    }

    public void OnHitBoxEnter(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            //Attack
            state = EnemyState.Attacking;
        }
    }

    public void OnHitBoxExit(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            state = EnemyState.Chasing;
        }
    }

    public void OnDetectionRangeEnter(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            attackTarget = collision.transform;
            state = EnemyState.Chasing;
        }
    }
    public void OnDetectionRangeExit(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            state = EnemyState.Idle;
            attackTarget = null;
        }
    }
}
