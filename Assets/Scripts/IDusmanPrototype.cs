using UnityEngine;

public interface IDusmanPrototype
{
    DusmanBase Clone(Vector3 pozisyon, Quaternion rotasyon);
}