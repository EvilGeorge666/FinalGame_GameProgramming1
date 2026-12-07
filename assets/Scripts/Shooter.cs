using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using static UnityEditor.PlayerSettings;

public class Shooter : MonoBehaviour
{
    public GameObject projectilePrefab;

    public List<GameObject> projectiles = new List<GameObject>();
    public List<GameObject> projectilesToRemove = new List<GameObject>();
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        RemoveProjectiles();
    }

    public void Shoot(Quaternion rotation)
    {
        projectiles.Add((GameObject)Instantiate(projectilePrefab, this.transform.localPosition, rotation));
    }

    private void RemoveProjectiles()
    {
        projectilesToRemove.Clear();
        foreach (var item in projectiles)
        {
            if (!item.activeSelf)
            {
                projectilesToRemove.Add(item);
            }
        }

        foreach (var item in projectilesToRemove)
        {
            projectiles.Remove(item);
        }
    }
}
