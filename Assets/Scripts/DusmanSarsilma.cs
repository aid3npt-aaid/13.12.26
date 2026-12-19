using System.Collections;
using UnityEngine;

[RequireComponent(typeof(DusmanSaglik))]
public class DusmanSarsilma : MonoBehaviour
{
    [Header("Sarsılma Ayarları")]
    [Tooltip("Sarsılmanın kaç saniye süreceğini buradan ayarlayabilirsin.")]
    [SerializeField] private float sarsilmaSuresi = 0.25f;

    [Tooltip("Sarsılmanın ne kadar şiddetli (geniş) olacağını belirler.")]
    [SerializeField] private float sarsilmaSiddeti = 0.12f;

    private DusmanSaglik _dusmanSaglik;
    private Coroutine _sarsilmaCoroutine;
    private int _sonBilinenCan;
    private bool _ilkBaslangicTamamlandi;

    private void Awake()
    {
        _dusmanSaglik = GetComponent<DusmanSaglik>();
    }

    private void OnEnable()
    {
        _dusmanSaglik.OnCanDegisti += CanDegistigindeTetikle;
    }

    private void OnDisable()
    {
        _dusmanSaglik.OnCanDegisti -= CanDegistigindeTetikle;
    }

    private void CanDegistigindeTetikle(int mevcutCan, int maksimumCan)
    {
        if (!_ilkBaslangicTamamlandi)
        {
            _sonBilinenCan = mevcutCan;
            _ilkBaslangicTamamlandi = true;
            return;
        }

        // Can azaldığında (son vuruş dahil) sarsılmayı başlat
        if (mevcutCan < _sonBilinenCan)
        {
            bool olumVurusuMu = mevcutCan <= 0;
            SarsilmayiBaslat(olumVurusuMu);
        }

        _sonBilinenCan = mevcutCan;
    }

    private void SarsilmayiBaslat(bool sarsilmaBitinceYokEt)
    {
        if (_sarsilmaCoroutine != null)
        {
            StopCoroutine(_sarsilmaCoroutine);
        }

        _sarsilmaCoroutine = StartCoroutine(SarsilmaRutini(sarsilmaBitinceYokEt));
    }

    private IEnumerator SarsilmaRutini(bool sarsilmaBitinceYokEt)
    {
        float gecenSure = 0f;
        Vector3 oncekiSapma = Vector3.zero;

        while (gecenSure < sarsilmaSuresi)
        {
            transform.localPosition -= oncekiSapma;

            float rastgeleX = Random.Range(-1f, 1f) * sarsilmaSiddeti;
            float rastgeleY = Random.Range(-1f, 1f) * sarsilmaSiddeti;
            oncekiSapma = new Vector3(rastgeleX, rastgeleY, 0f);

            transform.localPosition += oncekiSapma;

            gecenSure += Time.deltaTime;
            yield return null;
        }

        transform.localPosition -= oncekiSapma;
        _sarsilmaCoroutine = null;

        // Eğer bu son vuruşsa, sarsılma bittiği an düşmanı yok et
        if (sarsilmaBitinceYokEt)
        {
            Destroy(gameObject);
        }
    }
}