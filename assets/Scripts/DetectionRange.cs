using UnityEngine;

public class DetectionRange : MonoBehaviour
{
    public Enemy parentEnemy;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        parentEnemy.OnDetectionRangeEnter(collision);
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        parentEnemy.OnDetectionRangeExit(collision);
    }
}
