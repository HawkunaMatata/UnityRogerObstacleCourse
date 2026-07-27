using UnityEngine;
using UnityEngine.UI;
using TMPro;


public class Player2Scorer : MonoBehaviour
{

    [SerializeField] TMP_Text player2HealthText;
    [SerializeField] Image player2HealthBar;
    [SerializeField] DifficultyManager diffiMan;
    int hitPoints = 6;
    int hitPointsMax;
    float healthBarChange = 10;
    Image[] images;

    void Awake()
    {
        //Assigns values of p2 UI stuff and gets difficulty manager reference.
        player2HealthText = GameObject.Find("Player2UIContainer").GetComponentInChildren<TMP_Text>();
        player2HealthBar = GameObject.Find("Player2UIContainer").GetComponentInChildren<Image>();
        diffiMan = GameObject.Find("DifficultyManager").GetComponent<DifficultyManager>();
    }

    void Start()
    {
        //Sets starting health, max health, and damage amount based on active difficulty
        healthBarChange = 300 / diffiMan.activeDiffi.hitPointsMax;
        hitPoints = diffiMan.activeDiffi.hitPointsMax;
        hitPointsMax = diffiMan.activeDiffi.hitPointsMax;
        UpdateHealthBar();
    }
    
    //Deals damage to p2 and checks for defeat.
    public void TakeDamage()
    {
        hitPoints--;
        Debug.Log($"Your health is {hitPoints}");
        UpdateHealthBar();
        if (hitPoints <= 0) Defeat();
    }

    //updates the health bar and number to reflect health values.
    void UpdateHealthBar()
    {
        RectTransform rt = player2HealthBar.rectTransform;
        rt.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, (hitPointsMax - (hitPointsMax - hitPoints)) * healthBarChange);
        player2HealthText.text = hitPoints.ToString();
    }

    //Updates health values when difficulty is changed.
    public void HealthValuesChange(int newValue)
    {
        int difference = hitPoints - hitPointsMax;
        hitPointsMax = newValue;
        hitPoints = newValue + difference;
        healthBarChange = 300 / newValue;
        UpdateHealthBar();
    }

    //Alerts difficulty manager to check for defeat.
    void Defeat()
    {
        diffiMan.isP2Alive = false;
        diffiMan.DeathCheck();
    }
}
