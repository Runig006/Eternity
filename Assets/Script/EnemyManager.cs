using UnityEngine;
using System.Collections;

public class EnemyManager : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private Transform playerTransform;
    [SerializeField] private GameObject[] enemyPrefab;
    
    [Header("Spawn")]
    [SerializeField] private Vector2 spawnInterval = new Vector2(1.0f, 5.0f);
    [SerializeField] private float spawnHeight = 5f;
    [SerializeField] private float lateralSpread = 10f;
    
    [Header("Límites")]
    [SerializeField] private float minSpawnDistance = 20f;
    [SerializeField] private float maxSpawnDistance = 40f;
    
    private Transform enemiesParent;
    private Coroutine spawnCoroutine;
    
    private Vector3 worldForward;
    private Vector3 worldRight;

    private void Awake()
    {
        GameObject parentObj = new GameObject("Enemies");
        this.enemiesParent = parentObj.transform;
        this.worldForward = this.playerTransform.forward;
        this.worldRight = this.playerTransform.right;
    }

    public void StopGame()
    {
        this.StopAllCoroutines();
        Destroy(this.enemiesParent.gameObject);

        GameObject parentObj = new GameObject("Enemies");
        this.enemiesParent = parentObj.transform;
    }

    public void StartGame()
    {        
        this.spawnCoroutine = this.StartCoroutine(this.SpawnCoroutine());
    }

    private IEnumerator SpawnCoroutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(this.spawnInterval.x, this.spawnInterval.y));
            this.SpawnEnemy();
        }
    }

    private void SpawnEnemy()
    {
        float distance = Random.Range(this.minSpawnDistance, this.maxSpawnDistance);
        float lateralOffset = Random.Range(-this.lateralSpread, this.lateralSpread);

        Vector3 spawnPosition = this.playerTransform.position + this.worldForward * distance + this.worldRight * lateralOffset;
        spawnPosition.y = this.playerTransform.position.y + Random.Range(this.spawnHeight, this.spawnHeight * -1);

        GameObject enemy = Instantiate(this.enemyPrefab[Random.Range(0, this.enemyPrefab.Length-1 )], spawnPosition, Quaternion.identity);
        
        enemy.transform.SetParent(this.enemiesParent);
    }
}

