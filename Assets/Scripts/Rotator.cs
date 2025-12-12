using UnityEngine;

public class Rotator : MonoBehaviour
{
    public void Rotate(float rotationAngle)
    {
        transform.rotation = Quaternion.Euler(0, rotationAngle, 0);
    }
}