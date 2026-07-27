using UnityEngine;
using System.Collections.Generic;

public class EnemyController : MonoBehaviour
{
    [SerializeField] GameObject[] spawnPoints;
    [SerializeField] GameObject[] despawnPoints;
    [SerializeField] DifficultyManager diffiMan;
    [SerializeField] GameObject[] enemyArray;
    List<GameObject> activeEnemies = new List<GameObject>();
    public int currentEnemyCount = 6;

    void Awake()
    {
        activeEnemies.Clear();
    }

    void Start()
    {
        //gets enemy count from difficulty setting
        currentEnemyCount = diffiMan.activeDiffi.enemyCount;
        //Debug.Log($"we wanna be at {currentEnemyCount}");
        SpawnEnemies(currentEnemyCount);
    }

    //spawns the required enemies from pool into level and adds them to activeEnemies List. Is called at Start and whenever difficulty is increased.
    public void SpawnEnemies(int amountToAdd)
    {
        //Debug.Log($"Enemies to be added is {amountToAdd}");
        int currentTotal = activeEnemies.Count;
        for (int i = currentTotal; i < currentTotal + amountToAdd; i++)
        {
            enemyArray[i].transform.position = spawnPoints[i].transform.position;
            enemyArray[i].GetComponent<Chaser>().isActivated = true;
            GameObject anEnemy = enemyArray[i];
            activeEnemies.Add(anEnemy);
        }
        //Debug.Log($"Enemy count is {activeEnemies.Count}");
        currentEnemyCount = activeEnemies.Count;
    }

    //removes enemies to the level specified by active difficulty. Called when difficulty is reduced.
    public void DeleteEnemies(int amountToDelete)
    {
        //Debug.Log($"Amount to delete is {amountToDelete}");
        int iterationCount = 0;
        int currentTotal = activeEnemies.Count;
        for (int i = currentTotal - 1; i >= currentTotal - amountToDelete; i--)
        {
            enemyArray[i].transform.position = despawnPoints[iterationCount].transform.position;
            enemyArray[i].GetComponent<Chaser>().isActivated = false;
            activeEnemies.RemoveAt(i);
            //Debug.Log($"Enemy removed at {i}");
            iterationCount++;
        }
        //Debug.Log($"Enemy count is {activeEnemies.Count}");
        currentEnemyCount = activeEnemies.Count;
    }
}
