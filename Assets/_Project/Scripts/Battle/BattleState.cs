// Turn-based battle flow: Start -> PlayerTurn -> EnemyTurn -> (loop) -> Won / Lost
public enum BattleState
{
    Start,
    PlayerTurn,
    EnemyTurn,
    Won,
    Lost
}
