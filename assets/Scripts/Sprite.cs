using UnityEngine;

public class Sprite : MonoBehaviour
{
    public Vector3 direction;
    public float acceleration = 5f;
    public float maxSpeed = 20f;
    public float speed = 0;
    public float rotation = 0;

    public float MaxHealth;
    public float Health;
    public float damage;
    protected void RotateSprite()
    {
        if (direction != Vector3.zero)
        {
            Quaternion toRotation = Quaternion.LookRotation(Vector3.forward, direction);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, toRotation, rotation * Time.deltaTime);
        }
    }

    public virtual void Move()
    {
        transform.Translate(direction * speed * Time.deltaTime, Space.World);
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected virtual void Start()
    {
        Health = MaxHealth;
    }

    // Update is called once per frame
    protected virtual void Update()
    {
        Move();
    }

    public virtual void TakeDamage(float damage)
    {
        Health -= damage;
        if(Health <= 0)
        {
            Health = 0;
            this.gameObject.SetActive(false);
        }
    }

}
