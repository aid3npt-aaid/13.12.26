using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public abstract class MermiBase : MonoBehaviour, IMermiPrototype
{
    [Header("Temel Mermi Ayarları")]
    [SerializeField] protected float hiz = 12f;
    [SerializeField] protected int hasar = 1;
    [SerializeField] protected float ekranDisiPayi = 0.5f;

    protected Rigidbody2D _rb;
    protected Collider2D _collider;
    private float _ustSinirY;

    public int Hasar => hasar;

    protected virtual void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _collider = GetComponent<Collider2D>();

        _rb.gravityScale = 0f;
        _collider.isTrigger = true;
    }

    protected virtual void Start()
    {
        // Ana kameranın en üst Y koordinatını hesapla
        Camera anaKamera = Camera.main;
        if (anaKamera != null)
        {
            Vector3 ustNokta = anaKamera.ViewportToWorldPoint(new Vector3(0.5f, 1f, 0f));
            _ustSinirY = ustNokta.y + ekranDisiPayi;
        }
        else
        {
            _ustSinirY = 6f;
        }
    }

    protected virtual void Update()
    {
        HareketEt();
        KadrajKontrolu();
    }

    private void KadrajKontrolu()
    {
        // Mermi ekranın üst sınırını geçtiği an silinir
        if (transform.position.y > _ustSinirY)
        {
            Destroy(gameObject);
        }
    }

    protected abstract void HareketEt();

    public virtual MermiBase Clone(Vector3 pozisyon, Quaternion rotasyon)
    {
        MermiBase klon = Instantiate(this, pozisyon, rotasyon);
        klon.gameObject.SetActive(true);
        return klon;
    }

    protected virtual void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            if (other.TryGetComponent<DusmanSaglik>(out DusmanSaglik dusmanSaglik))
            {
                dusmanSaglik.HasarAl(hasar);
            }

            Destroy(gameObject);
        }
    }
}