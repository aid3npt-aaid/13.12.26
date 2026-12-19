public class OyuncuNormalState : IOyuncuState
{
    private readonly OyuncuStateMachine _stateMachine;

    public OyuncuNormalState(OyuncuStateMachine stateMachine)
    {
        _stateMachine = stateMachine;
    }

    public void Enter()
    {
        _stateMachine.NormalGorunumeGec();
    }

    public void Update()
    {
        // Normal durumda ekstra zamanlayıcı gerekmiyor
    }

    public void Exit() { }
}