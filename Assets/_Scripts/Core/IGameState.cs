public interface IGameState
{
    GameStateId Id { get; }
    void OnEnter(GameStateTransition transition);
    void OnExit(GameStateTransition transition);
    void Tick(float deltaTime);
}
