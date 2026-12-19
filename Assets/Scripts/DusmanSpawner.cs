using System;
using UnityEngine;

public class DusmanSpawner : MonoBehaviour
{
    [Header("Düşman Prototipleri (3 Farklı Gemi)")]
    [SerializeField] private DusmanBase[] dusmanPrototipleri;

    [Header("Game Loop Tempo Ayarları")]
    [Tooltip("Kaç saniyede bir yeni düşman geleceğini belirler.")]
    [SerializeField] private float uretimAraligi = 1.5f;

    [Tooltip("Düşmanların ekranın kenarlarından taşmaması için bırakılan kenar boşluğu.")]
    [SerializeField] private float kenarBoslugu = 0.8f;

    // EDA: Yeni düşman üretildiğinde dinleyicilere bildirir
    public static event Action<DusmanBase> OnDusmanUretildi;

    private Camera _anaKamera;
    private float _minX;
    private float _maxX;
    private float _ustSpawnY;
    private float _tempoSayaci;

    private void Awake()
    {
        _anaKamera = Camera.main;
        // Oyun başlar başlamaz ilk düşmanın hemen gelmesi için sayacı dolu başlatıyoruz
        _tempoSayaci = uretimAraligi;
    }

    private void Start()
    {
        EkranUstSinirlariniHesapla();
    }

    private void EkranUstSinirlariniHesapla()
    {
        if (_anaKamera == null) return;

        Vector3 solUst = _anaKamera.ViewportToWorldPoint(new Vector3(0f, 1f, 0f));
        Vector3 sagUst = _anaKamera.ViewportToWorldPoint(new Vector3(1f, 1f, 0f));

        _minX = solUst.x + kenarBoslugu;
        _maxX = sagUst.x - kenarBoslugu;
        _ustSpawnY = solUst.y + 0.7f; // Ekranın hemen üst sınırının biraz dışından doğsun
    }

    // Game Loop: Belirli bir tempoda sürekli çalışan oyun döngüsü
    private void Update()
    {
        if (dusmanPrototipleri == null || dusmanPrototipleri.Length == 0) return;

        _tempoSayaci += Time.deltaTime;

        if (_tempoSayaci >= uretimAraligi)
        {
            RastgeleDusmanUret();
            _tempoSayaci = 0f;
        }
    }

    private void RastgeleDusmanUret()
    {
        // 3 düşman prototipi arasından rastgele birini seç
        int rastgeleIndex = UnityEngine.Random.Range(0, dusmanPrototipleri.Length);
        IDusmanPrototype secilenPrototip = dusmanPrototipleri[rastgeleIndex];

        if (secilenPrototip == null) return;

        // Ekranın üst bölümünde rastgele yatay (X) konum belirle
        float rastgeleX = UnityEngine.Random.Range(_minX, _maxX);
        Vector3 dogusPozisyonu = new Vector3(rastgeleX, _ustSpawnY, 0f);

        // Prototype Pattern: Seçilen prototipi klonla
        DusmanBase uretilenDusman = secilenPrototip.Clone(dogusPozisyonu, Quaternion.identity);

        // EDA: Üretim olayını duyur
        OnDusmanUretildi?.Invoke(uretilenDusman);
    }
}