using System;
using UnityEngine;

public class MermiYoneticisi : MonoBehaviour
{
    [Header("Mermi Prototipleri (Prefablar)")]
    [SerializeField] private MermiBase mermiTipi01Prototip;
    [SerializeField] private MermiBase mermiTipi02Prototip;
    [SerializeField] private MermiBase mermiTipi03Prototip;

    [Header("Seviye Geçiş Eşikleri")]
    [SerializeField] private int seviye2IcinGerekenKill = 2;
    [SerializeField] private int seviye3IcinGerekenKill = 5;

    // EDA: Silah seviyesi değiştiğinde (1, 2 veya 3) dinleyicilere bildirir
    public static event Action<int> OnSilahSeviyesiDegisti;

    private IMermiPrototype _aktifPrototip;
    private int _vurulanDusmanSayisi;
    private int _aktifSeviye = 1;

    private void Awake()
    {
        _vurulanDusmanSayisi = 0;
        _aktifSeviye = 1;
        _aktifPrototip = mermiTipi01Prototip;
    }

    private void Start()
    {
        // Oyun başladığında başlangıç seviyesini (1) dinleyicilere bildir
        OnSilahSeviyesiDegisti?.Invoke(_aktifSeviye);
    }

    private void OnEnable()
    {
        OyuncuStateMachine.OnOyuncuAtesEtti += AtesEt;
        DusmanSaglik.OnHerhangiBirDusmanOldu += DusmanVurulduBildir;
    }

    private void OnDisable()
    {
        OyuncuStateMachine.OnOyuncuAtesEtti -= AtesEt;
        DusmanSaglik.OnHerhangiBirDusmanOldu -= DusmanVurulduBildir;
    }

    private void AtesEt(Vector3 namluPozisyonu)
    {
        if (_aktifPrototip == null) return;

        _aktifPrototip.Clone(namluPozisyonu, Quaternion.identity);
    }

    public void DusmanVurulduBildir()
    {
        _vurulanDusmanSayisi++;
        SilahSeviyesiniGuncelle();
    }

    private void SilahSeviyesiniGuncelle()
    {
        int yeniSeviye = 1;

        if (_vurulanDusmanSayisi >= seviye3IcinGerekenKill)
        {
            yeniSeviye = 3;
            _aktifPrototip = mermiTipi03Prototip;
        }
        else if (_vurulanDusmanSayisi >= seviye2IcinGerekenKill)
        {
            yeniSeviye = 2;
            _aktifPrototip = mermiTipi02Prototip;
        }
        else
        {
            yeniSeviye = 1;
            _aktifPrototip = mermiTipi01Prototip;
        }

        // Sadece seviye gerçekten değiştiyse olayı yayınla
        if (yeniSeviye != _aktifSeviye)
        {
            _aktifSeviye = yeniSeviye;
            OnSilahSeviyesiDegisti?.Invoke(_aktifSeviye);
            Debug.Log($"Silah Seviyesi Güncellendi: Seviye {_aktifSeviye}");
        }
    }

    [ContextMenu("Test: 1 Düşman Öldür (+1 Kill)")]
    private void TestKillEkle()
    {
        DusmanVurulduBildir();
    }
}