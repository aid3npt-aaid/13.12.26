public class AtesEtKomutu : ICommand
{
    private readonly OyuncuStateMachine _stateMachine;

    public AtesEtKomutu(OyuncuStateMachine stateMachine)
    {
        _stateMachine = stateMachine;
    }

    public void Execute()
    {
        _stateMachine.AtesBaslat();
    }
}