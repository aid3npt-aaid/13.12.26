using UnityEngine;

[RequireComponent(typeof(OyuncuHareket))]
[RequireComponent(typeof(OyuncuStateMachine))]
public class OyuncuGirdi : MonoBehaviour
{
    private OyuncuHareket _oyuncuHareket;
    private OyuncuStateMachine _stateMachine;

    private ICommand _solaGitKomutu;
    private ICommand _sagaGitKomutu;
    private ICommand _atesEtKomutu;

    private void Awake()
    {
        _oyuncuHareket = GetComponent<OyuncuHareket>();
        _stateMachine = GetComponent<OyuncuStateMachine>();
    }

    private void Start()
    {
        _solaGitKomutu = new YatayHareketKomutu(_oyuncuHareket, -1f);
        _sagaGitKomutu = new YatayHareketKomutu(_oyuncuHareket, 1f);
        _atesEtKomutu = new AtesEtKomutu(_stateMachine);
    }

    private void Update()
    {
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
        {
            _solaGitKomutu.Execute();
        }
        else if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
        {
            _sagaGitKomutu.Execute();
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            _atesEtKomutu.Execute();
        }
    }
}