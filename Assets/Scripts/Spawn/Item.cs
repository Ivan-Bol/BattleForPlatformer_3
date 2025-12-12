using System;
using UnityEngine;

public class Item : MonoBehaviour
{
    public event Action<Item> ItemDestroyed;

    public void ReceivePosition(Vector2 position)
    {
        transform.position = position;
    }

    public void SelfDestruct()
    {
        ItemDestroyed?.Invoke(this);
    }
}