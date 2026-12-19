using UnityEngine;

public interface IMermiPrototype
{
    MermiBase Clone(Vector3 pozisyon, Quaternion rotasyon);
}