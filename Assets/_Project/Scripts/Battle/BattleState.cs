// Turn-based battle flow: Start -> PlayerTurn -> EnemyTurn -> (loop) -> Won / Lost
public enum BattleState
{
    Start,
    PlayerTurn,
    EnemyTurn,
    Won,
    Lost
}

// Actions available to a unit on its turn (Skills and Divine Intervention come in a later stage)
public enum BattleAction
{
    Attack,
    Defend
}
