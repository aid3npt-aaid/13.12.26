using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(DusmanSaglik))]
public class DusmanRenkDegistirici : MonoBehaviour
{
    [Header("Hasar Renk Ayarı")]
    [SerializeField] private Color tamHasarRengi = Color.red;

    private SpriteRenderer _spriteRenderer;
    private DusmanSaglik _dusmanSaglik;
    private Color _orijinalRenk;

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _dusmanSaglik = GetComponent<DusmanSaglik>();
        _orijinalRenk = _spriteRenderer.color;
    }

    private void OnEnable()
    {
        // Observer Pattern: Can değişimi olayına abone ol
        _dusmanSaglik.OnCanDegisti += RengiGuncelle;
    }

    private void OnDisable()
    {
        // Bellek sızıntısını önlemek için abonelikten çık
        _dusmanSaglik.OnCanDegisti -= RengiGuncelle;
    }

    private void RengiGuncelle(int mevcutCan, int maksimumCan)
    {
        if (maksimumCan <= 0) return;

        // Can azaldıkça (1.0 -> 0.0) orijinal renkten tamHasarRengi'ne geçiş yap
        float canOrani = (float)mevcutCan / maksimumCan;
        _spriteRenderer.color = Color.Lerp(tamHasarRengi, _orijinalRenk, canOrani);
    }
}