using UnityEngine;

public class Projectile : Sprite
{
    public string opponentTag;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected override void Start()
    {
        base.Start();
    }

    // Update is called once per frame
    protected override void Update()
    {
        base.Update();
    }
    public override void Move()
    { 
        transform.Translate(Vector3.up * speed * Time.deltaTime, Space.Self);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision != null)
        {
            if(collision.collider.tag == opponentTag)
            {
                Sprite opponent = collision.gameObject.GetComponent<Sprite>();
                if(opponent != null)
                {
                    opponent.TakeDamage(damage);
                }
            }
            this.gameObject.SetActive(false);
        }
    }
}
