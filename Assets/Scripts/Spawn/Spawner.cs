using UnityEngine;
using System.Collections.Generic;

public class Spawner : MonoBehaviour
{
    [SerializeField] private List<Transform> _spawnPoints;
    [SerializeField] private Item _itemPrefab;

    private void Start()
    {
        if (_spawnPoints.Count > 0)
        {
            for (int i = 0; i < _spawnPoints.Count; i++)
                SpawnItem(_spawnPoints[i].position);
        }
    }

    private void SpawnItem(Vector3 position)
    {
        Item item = Instantiate(_itemPrefab);
        item.ReceivePosition(position);
        item.ItemDestroyed += DestroyItem;
    }

    private void DestroyItem(Item item)
    {
        item.ItemDestroyed -= DestroyItem;
        Destroy(item.gameObject);
    }
}