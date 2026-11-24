using UnityEngine;

public class EnemyHitBox : MonoBehaviour
{
    public Enemy parentEnemy;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        parentEnemy.OnHitBoxEnter(collision);
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        parentEnemy.OnHitBoxExit(collision);
    }
}
