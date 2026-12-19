using System;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(DusmanSaglik))]
public class DusmanBase : MonoBehaviour, IDusmanPrototype
{
    [Header("Düşman Hareket Ayarları")]
    [SerializeField] private float hareketHizi = 3f;
    [SerializeField] private float altEkranDisiPayi = 1f;

    // EDA: İleride skor, ses veya can sistemi bağlamak istersen dinleyebileceğin olay
    public static event Action OnDusmanKacti;

    private float _altSinirY;

    protected virtual void Start()
    {
        Camera anaKamera = Camera.main;
        if (anaKamera != null)
        {
            Vector3 altNokta = anaKamera.ViewportToWorldPoint(new Vector3(0.5f, 0f, 0f));
            _altSinirY = altNokta.y - altEkranDisiPayi;
        }
        else
        {
            _altSinirY = -6f;
        }
    }

    protected virtual void Update()
    {
        // Space.World kullanıyoruz ki DusmanSarsilma'nın yerel titremesi hareketi bozmasın
        transform.Translate(Vector3.down * hareketHizi * Time.deltaTime, Space.World);

        if (transform.position.y < _altSinirY)
        {
            OnDusmanKacti?.Invoke();
            Destroy(gameObject);
        }
    }

    // Prototype Pattern: Kendisinden yeni bir düşman klonu üretir
    public virtual DusmanBase Clone(Vector3 pozisyon, Quaternion rotasyon)
    {
        DusmanBase klon = Instantiate(this, pozisyon, rotasyon);
        klon.gameObject.SetActive(true);
        return klon;
    }
}