using UnityEngine;

public class MermiTipi01 : MermiBase
{
    protected override void HareketEt()
    {
        // Dümdüz yukarı ilerler
        transform.Translate(Vector3.up * hiz * Time.deltaTime, Space.Self);
    }
}