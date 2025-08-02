using System.Collections;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    [SerializeField]
    private GameObject _enemyPrefab;
    [SerializeField]
    private GameObject _enemyContainer;

    private bool _keepSpawning = true;
    void Start()
    {
        StartCoroutine(SpawnRoutine());
    }

    IEnumerator SpawnRoutine()
    {
        while (_keepSpawning)
        {
            Vector3 position = new Vector3(Random.Range(-9.43f, 9.43f), 8.1f, 0);
            GameObject newEnenmy = Instantiate(_enemyPrefab, position, Quaternion.identity);
            newEnenmy.transform.parent = _enemyContainer.transform;
            yield return new WaitForSeconds(5.0f);
        }
    }

    public void OnPlayerDeath()
    {
        _keepSpawning = false;
    }
}
