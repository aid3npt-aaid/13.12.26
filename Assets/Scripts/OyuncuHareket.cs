using System;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class OyuncuHareket : MonoBehaviour
{
    [Header("Hareket Ayarları")]
    [SerializeField] private float hareketHizi = 8f;

    // EDA: Animasyon, ses veya diğer sistemlerin dinleyebilmesi için hareket olayı
    // Parametre olarak yönü (-1: sol, 1: sağ) gönderir
    public static event Action<float> OnOyuncuHareketEtti;

    private Camera _anaKamera;
    private SpriteRenderer _spriteRenderer;
    private float _minX;
    private float _maxX;

    private void Awake()
    {
        // Kendi bileşen ve kamera referanslarını önbelleğe alıyoruz
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _anaKamera = Camera.main;
    }

    private void Start()
    {
        EkranSinirlariniHesapla();
    }

    private void EkranSinirlariniHesapla()
    {
        if (_anaKamera == null) return;

        // Sprite'ın yarım genişliğini alıyoruz ki karakterin yarısı ekran dışına taşmasın
        float yariGenislik = _spriteRenderer.bounds.extents.x;

        Vector3 solAlt = _anaKamera.ViewportToWorldPoint(new Vector3(0f, 0f, 0f));
        Vector3 sagAlt = _anaKamera.ViewportToWorldPoint(new Vector3(1f, 0f, 0f));

        _minX = solAlt.x + yariGenislik;
        _maxX = sagAlt.x - yariGenislik;
    }

    public void YatayHareketEt(float yon)
    {
        Vector3 yeniPozisyon = transform.position;
        yeniPozisyon.x += yon * hareketHizi * Time.deltaTime;

        // Sadece X eksenini ekran sınırları içinde tutuyoruz, Y sabit kalır
        yeniPozisyon.x = Mathf.Clamp(yeniPozisyon.x, _minX, _maxX);
        transform.position = yeniPozisyon;

        // EDA: Dinleyicilere hareket bilgisini duyur
        OnOyuncuHareketEtti?.Invoke(yon);
    }
}