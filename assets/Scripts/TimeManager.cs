using UnityEngine;

public class TimeManager : MonoBehaviour
{
    public double elapsedTime = 0;

    // Update is called once per frame
    void Update()
    {
       if(GameStateManager.state == GameState.Playing)
        {
            elapsedTime += Time.deltaTime;
        }
    }
}
