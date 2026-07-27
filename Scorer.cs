using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Scorer : MonoBehaviour
{
	[SerializeField] TMP_Text canvasText;
	[SerializeField] TMP_Text coinsText;
	[SerializeField] DifficultyManager diffiMan;
	[SerializeField] Image healthBar;
	int hitPoints = 6;
	int hitPointsMax;
	float healthBarChange = 10;
	float coinScore = 0f;


    void Start()
	{
		//sets value for how much a hit should affect the health bar
		healthBarChange = 300 / diffiMan.activeDiffi.hitPointsMax;
		//sets current hit points
		hitPoints = diffiMan.activeDiffi.hitPointsMax;
		//sets max hit points
		hitPointsMax = diffiMan.activeDiffi.hitPointsMax;
		UpdateHealthBar();
    }

	//reduces player hit points and checks for defeat
	public void TakeDamage()
	{
		hitPoints--;
		Debug.Log($"Your health is {hitPoints}");
		UpdateHealthBar();
		if (hitPoints <= 0) Defeat();
    }

	//updates the health bar to reflect current hit points
	void UpdateHealthBar()
	{
        RectTransform rt = healthBar.rectTransform;
        rt.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, (hitPointsMax - (hitPointsMax - hitPoints)) * healthBarChange);
        canvasText.text = hitPoints.ToString();
    }

	//updates new health values when difficulty is changed
	public void HealthValuesChange(int newValue)
	{
		int difference = hitPoints - hitPointsMax;
		hitPointsMax = newValue;
		hitPoints = newValue + difference;
        healthBarChange = 300 / newValue;
		UpdateHealthBar();
    }

	//game over gg wp. Now handled through difficulty manager to incorporate co-op play.
	void Defeat()
	{
		diffiMan.isP1Alive = false;
		diffiMan.DeathCheck();
	}

	//Increases score when a coin is collected. Score is now good.
	public void ScorePlus()
	{
		coinScore++;
        coinsText.text = coinScore.ToString();
    }
}
