using UnityEngine;
using TMPro;

public class DifficultyManager : MonoBehaviour
{
    [SerializeField] public SOMovementValues[] difficultySOs;
    [SerializeField] EnemyController enemyController;
    [SerializeField] GameObject player;
    [SerializeField] GameObject roger2;
    [SerializeField] GameObject roger2Spawn;
    [SerializeField] TMP_Text failureText;
    [SerializeField] CameraTarget cameraTarget;
    public SOMovementValues activeDiffi;
    public bool isCoop = false;
    public GameObject player2;
    public bool isP1Alive = true;
    public bool isP2Alive = true;
    
    void Awake()
    {        
        //sets diffi to default
        activeDiffi = difficultySOs[2];
        isP1Alive = true;
        isP2Alive = true;
        failureText.enabled = false;
        Time.timeScale = 1f;

    }

    //Determines which function in EnemyController to call when difficulty is changed; add or remove enemies?
    public void UpdateEnemyCount()
    {
        //Debug.Log($"enemy count should be {activeDiffi.enemyCount}");
        //Debug.Log($"Target enemy count {enemyController.currentEnemyCount}");
        if (activeDiffi.enemyCount > enemyController.currentEnemyCount)
        {
            int amountToAdd = activeDiffi.enemyCount - enemyController.currentEnemyCount;
            enemyController.SpawnEnemies(amountToAdd);
        }
        else
        {
            int amountToDelete = enemyController.currentEnemyCount - activeDiffi.enemyCount;
            enemyController.DeleteEnemies(amountToDelete);
        }
    }

    //Updates player 1 and 2 health values when difficulty is changed.
    public void UpdateHealthValues()
    {
        player.GetComponent<Scorer>().HealthValuesChange(activeDiffi.hitPointsMax);
        if (isCoop) player2.GetComponent<Player2Scorer>().HealthValuesChange(activeDiffi.hitPointsMax);
    }

    //Spawns player 2 when co-op is toggled, updating it's health values and the camera target tracking.
    public void SpawnCoopPlayer()
    {
        player2 = Instantiate(roger2, roger2Spawn.transform.position, Quaternion.identity);
        isCoop = true;
        Debug.Log("Co-op activated. Arrow keys to move, right shift to jump and right ctrl for force push.");
        UpdateHealthValues();
        cameraTarget.GetP2Reference();
    }

    //Removes player2. Likely buggy, untested.
    public void DespawnCoopPlayer()
    {
        Destroy(player2);
        isCoop = false;
    }

    //triggered on p1 or p2 death. If not co-op, game over, if co-op, checks if both players are dead.
    public void DeathCheck()
    {
        if (!isP1Alive)
        {
            player.GetComponent<Mover>().isAlive = false;
            if (!isCoop)
            {
                Time.timeScale = 0f;
                failureText.enabled = true;
            }
        }
        if (!isP2Alive)
        {
            player2.GetComponent<CoopMover>().isAlive = false;
        }
        if (!isP1Alive && !isP2Alive)
        {
            Time.timeScale = 0f;
            failureText.enabled = true;
        }
    }

}
