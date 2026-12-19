using UnityEngine;

public class MermiTipi03 : MermiBase
{
    [Header("Üçlü Yayılım Ayarı")]
    [SerializeField] private float yayilimAcisi = 15f;

    protected override void HareketEt()
    {
        // Kendi baktığı açı yönünde (Space.Self) ilerler
        transform.Translate(Vector3.up * hiz * Time.deltaTime, Space.Self);
    }

    public override MermiBase Clone(Vector3 pozisyon, Quaternion rotasyon)
    {
        // Ortadaki ana mermi
        MermiBase ortaMermi = Instantiate(this, pozisyon, rotasyon);
        ortaMermi.gameObject.SetActive(true);

        // Sol açılı klon
        Quaternion solRotasyon = rotasyon * Quaternion.Euler(0f, 0f, yayilimAcisi);
        MermiBase solMermi = Instantiate(this, pozisyon, solRotasyon);
        solMermi.gameObject.SetActive(true);

        // Sağ açılı klon
        Quaternion sagRotasyon = rotasyon * Quaternion.Euler(0f, 0f, -yayilimAcisi);
        MermiBase sagMermi = Instantiate(this, pozisyon, sagRotasyon);
        sagMermi.gameObject.SetActive(true);

        return ortaMermi;
    }
}