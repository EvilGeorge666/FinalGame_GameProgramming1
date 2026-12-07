using UnityEngine;

public enum GameState {Win, Playing, GameOver }
public static class GameStateManager
{
    public static GameState state = GameState.Playing;
}
