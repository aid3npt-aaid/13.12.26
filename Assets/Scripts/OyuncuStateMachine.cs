using System;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class OyuncuStateMachine : MonoBehaviour
{
    [Header("Durum Görselleri (Teams Varlıkları)")]
    [SerializeField] private Sprite normalDurumSprite;
    [SerializeField] private Sprite atesDurumSprite;

    [Header("Görsel Boyut (Scale) Ayarı")]
    [SerializeField] private Vector3 atesDurumOlcekCarpani = new Vector3(1.2f, 1.2f, 1f);

    [Header("Ateş ve Kıvılcım Ayarları")]
    [SerializeField] private float atesDurumSuresi = 0.2f;
    [SerializeField] private Transform namluNoktasi;
    [SerializeField] private GameObject kivilcimPrefab;

    // EDA: 3. Adımda mermi üreticisi bu olayı dinleyerek ateş edecek
    public static event Action<Vector3> OnOyuncuAtesEtti;

    public IOyuncuState NormalState { get; private set; }
    public IOyuncuState AtesState { get; private set; }
    public float AtesDurumSuresi => atesDurumSuresi;

    private IOyuncuState _mevcutDurum;
    private SpriteRenderer _spriteRenderer;
    private Vector3 _baslangicOlcegi;

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _baslangicOlcegi = transform.localScale;

        // Durum nesnelerini önbelleğe alıyoruz
        NormalState = new OyuncuNormalState(this);
        AtesState = new OyuncuAtesState(this);
    }

    private void Start()
    {
        // Oyun başlarken normal durumda başla
        DurumDegistir(NormalState);
    }

    private void Update()
    {
        _mevcutDurum?.Update();
    }

    public void DurumDegistir(IOyuncuState yeniDurum)
    {
        _mevcutDurum?.Exit();
        _mevcutDurum = yeniDurum;
        _mevcutDurum.Enter();
    }

    public void AtesBaslat()
    {
        if (_mevcutDurum == AtesState) return;

        DurumDegistir(AtesState);
    }

    public void NormalGorunumeGec()
    {
        if (normalDurumSprite != null)
            _spriteRenderer.sprite = normalDurumSprite;

        transform.localScale = _baslangicOlcegi;
    }

    public void AtesGorunumuneGec()
    {
        if (atesDurumSprite != null)
            _spriteRenderer.sprite = atesDurumSprite;

        transform.localScale = Vector3.Scale(_baslangicOlcegi, atesDurumOlcekCarpani);
    }

    public void AtesEtmeOlayiniTetikle()
    {
        Vector3 cikisPozisyonu = namluNoktasi != null ? namluNoktasi.position : transform.position;

        if (kivilcimPrefab != null)
        {
            GameObject kivilcim = Instantiate(kivilcimPrefab, cikisPozisyonu, Quaternion.identity);
            Destroy(kivilcim, 0.25f);
        }

        OnOyuncuAtesEtti?.Invoke(cikisPozisyonu);
    }
}