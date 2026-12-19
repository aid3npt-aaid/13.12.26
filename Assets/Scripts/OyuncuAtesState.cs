using UnityEngine;

public class OyuncuAtesState : IOyuncuState
{
    private readonly OyuncuStateMachine _stateMachine;
    private float _kalanSure;

    public OyuncuAtesState(OyuncuStateMachine stateMachine)
    {
        _stateMachine = stateMachine;
    }

    public void Enter()
    {
        _kalanSure = _stateMachine.AtesDurumSuresi;
        _stateMachine.AtesGorunumuneGec();
        _stateMachine.AtesEtmeOlayiniTetikle();
    }

    public void Update()
    {
        _kalanSure -= Time.deltaTime;
        if (_kalanSure <= 0f)
        {
            _stateMachine.DurumDegistir(_stateMachine.NormalState);
        }
    }

    public void Exit() { }
}