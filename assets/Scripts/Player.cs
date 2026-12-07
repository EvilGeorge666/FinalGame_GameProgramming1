using UnityEngine;

public class Player : Sprite
{
    public InputHandler input;
    public UIHandler UI;

    private Shooter shooter;

    
    public override void Move()
    {
        /*
        if (input.UpdateSpeed())
        {
            // 2. Increase speed gradually over time
            speed += acceleration * Time.deltaTime;
            speed = Mathf.Clamp(speed, 0, maxSpeed);
        }
        else
        {
            speed = 0;
        }

        base.Move();
        */
        if (input.UpdateSpeed())
        {
           speed = maxSpeed;
        }
        else
        {
            speed = 0;
        }

        base.Move();
    }
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected override void Start()
    {
        shooter = gameObject.GetComponent<Shooter>();
        base.Start();
    }

    private void Shoot()
    {
        if(input.UpdateShoot())
        {
            Debug.Log(direction);
            shooter.Shoot(rotation);
        }
    }

    // Update is called once per frame
    protected override void Update()
    {
        if (GameStateManager.state == GameState.Playing)
        {
            direction = input.UpdateKeyBoardInput();
            base.Update();
            RotateSprite();
            Shoot();
        }
    }

    public override void TakeDamage(float damage)
    {
        Health -= damage;
        if (Health <= 0)
        {
            Health = 0;
            this.gameObject.SetActive(false);
            UI.GameOver();
        }
    }
}
