using UnityEngine;

public class MermiTipi02 : MermiBase
{
    [Header("Dalga Hareketi Ayarları")]
    [SerializeField] private float dalgaFrekansi = 15f;
    [SerializeField] private float dalgaGenisligi = 4f;

    private float _gecenSure;

    protected override void HareketEt()
    {
        _gecenSure += Time.deltaTime;

        // Yatay ve dikey hız bileşenlerini hesapla
        float yatayHiz = Mathf.Cos(_gecenSure * dalgaFrekansi) * dalgaGenisligi;
        Vector3 hizVektoru = new Vector3(yatayHiz, hiz, 0f);

        // 1. Dünya koordinatına göre dalgalı hareket ettir
        transform.Translate(hizVektoru * Time.deltaTime, Space.World);

        // 2. Merminin yukarı uç noktasını (Vector3.up) hareket yönüne doğru döndür
        float aci = Mathf.Atan2(hizVektoru.y, hizVektoru.x) * Mathf.Rad2Deg - 90f;
        transform.rotation = Quaternion.Euler(0f, 0f, aci);
    }
}