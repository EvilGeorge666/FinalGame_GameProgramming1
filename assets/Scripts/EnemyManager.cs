using System.Collections.Generic;
using UnityEngine;

public class EnemyHandler : MonoBehaviour
{
    public UIHandler UI;
    public List<GameObject> enemies = new List<GameObject>();
    public List<GameObject> enemiesToRemove = new List<GameObject>();
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        RemoveDeactivatedEnemies();
        if (enemies.Count <= 0 )
        {
            //Win
            UI.Win();
        }
    }

    private void RemoveDeactivatedEnemies()
    {
        enemiesToRemove.Clear();
        foreach (var enemy in enemies)
        {
            if (!enemy.activeSelf)
            {
                enemiesToRemove.Add(enemy);
            }
        }

        foreach (var enemy in enemiesToRemove)
        {
            enemies.Remove(enemy);
        }
    }
}
