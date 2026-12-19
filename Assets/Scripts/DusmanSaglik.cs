using System;
using UnityEngine;

public class DusmanSaglik : MonoBehaviour
{
    [Header("Can Ayarları")]
    [SerializeField] private int maksimumCan = 3;

    // Observer 1 (Yerel): Renk değişimi ve sarsılma bileşenleri dinler
    public event Action<int, int> OnCanDegisti;

    // Observer 2 (Global EDA): MermiYoneticisi dinler ve öldürme sayacını artırır
    public static event Action OnHerhangiBirDusmanOldu;

    private int _mevcutCan;
    private Collider2D _collider;
    private bool _olduMu;

    private void Awake()
    {
        _mevcutCan = maksimumCan;
        _collider = GetComponent<Collider2D>();
    }

    private void Start()
    {
        OnCanDegisti?.Invoke(_mevcutCan, maksimumCan);
    }

    public void HasarAl(int hasarMiktari)
    {
        if (_olduMu || _mevcutCan <= 0) return;

        _mevcutCan -= hasarMiktari;
        _mevcutCan = Mathf.Max(_mevcutCan, 0);

        // Gözlemcilere (Renk ve Sarsılma) can değişimini bildir
        OnCanDegisti?.Invoke(_mevcutCan, maksimumCan);

        if (_mevcutCan <= 0)
        {
            Ol();
        }
    }

    private void Ol()
    {
        _olduMu = true;

        // Ölüm animasyonu/sarsılması oynarken arkadaki düşmanlara sıkılan mermileri engellemesin
        if (_collider != null)
        {
            _collider.enabled = false;
        }

        // Silah yükseltme sayacını anında güncelle
        OnHerhangiBirDusmanOldu?.Invoke();

        // Eğer objede sarsılma bileşeni yoksa doğrudan yok et; varsa sarsılma bitince yok edecek
        if (!TryGetComponent<DusmanSarsilma>(out _))
        {
            Destroy(gameObject);
        }
    }
}