using UnityEngine;

[CreateAssetMenu(fileName = "SOMovementValues", menuName = "Scriptable Objects/SOMovementValues")]
public class SOMovementValues : ScriptableObject
{
    public int moveSpeed = 10;
    public int enemyMoveSpeed = 10;
    public int enemyCount = 6;
    public float rotationSpeed = 0.5f;
    public float translateSpeed = 1f;
    public float downwardForce = -10f;
    public int hitPointsMax = 8;
}
