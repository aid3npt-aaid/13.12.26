using UnityEngine;

[RequireComponent(typeof(ParticleSystem))]
public class NamluKivilcimEfekti : MonoBehaviour
{
    [Header("Kıvılcım Fırlatma Ayarı")]
    [SerializeField] private int atisBasinaParcacikSayisi = 12;

    [Header("Seviyelere Göre Kıvılcım Renkleri")]
    [SerializeField] private Color seviye1Rengi = new Color(0.2f, 0.8f, 1f, 1f);   // Mavi / Camgöbeği
    [SerializeField] private Color seviye2Rengi = new Color(0.85f, 0.3f, 1f, 1f); // Mor / Pembe
    [SerializeField] private Color seviye3Rengi = new Color(1f, 0.35f, 0.05f, 1f); // Turuncu / Ateş Kırmızısı

    private ParticleSystem _particleSystem;
    private ParticleSystem.MainModule _mainModule;

    private void Awake()
    {
        _particleSystem = GetComponent<ParticleSystem>();
        _mainModule = _particleSystem.main;
    }

    private void OnEnable()
    {
        OyuncuStateMachine.OnOyuncuAtesEtti += KivilcimFirlat;
        MermiYoneticisi.OnSilahSeviyesiDegisti += RengiGuncelle;
    }

    private void OnDisable()
    {
        OyuncuStateMachine.OnOyuncuAtesEtti -= KivilcimFirlat;
        MermiYoneticisi.OnSilahSeviyesiDegisti -= RengiGuncelle;
    }

    private void RengiGuncelle(int seviye)
    {
        switch (seviye)
        {
            case 1:
                _mainModule.startColor = seviye1Rengi;
                break;
            case 2:
                _mainModule.startColor = seviye2Rengi;
                break;
            case 3:
                _mainModule.startColor = seviye3Rengi;
                break;
        }
    }

    private void KivilcimFirlat(Vector3 namluPozisyonu)
    {
        if (_particleSystem == null) return;

        _particleSystem.Emit(atisBasinaParcacikSayisi);
    }
}