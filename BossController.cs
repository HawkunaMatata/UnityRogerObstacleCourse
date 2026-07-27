using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class BossController : MonoBehaviour
{
    [SerializeField] TMP_Text victoryText;
    [SerializeField] TMP_Text bossText1;
    [SerializeField] TMP_Text bossText2;
    [SerializeField] TMP_Text bossText3;
    [SerializeField] TMP_Text bossText4;
    [SerializeField] TMP_Text bossText5;
    [SerializeField] Image bossBar;
    [SerializeField] GameObject roger;
    [SerializeField] GameObject projPrefab;
    float bossHealth = 4f;
    float textTimer = 0f;
    [SerializeField] float textTimeLength = 1500f;
    bool isTextActive;
    [SerializeField] GameObject[] bossPlates;
    float healthBarChange = 350f;
    TMP_Text activeText;
    float projTimer = 0f;
    float projCooldown = 1500f;
    float projSpeed = 4f;

    void Start()
    {
        //disables Boss-related UI stuff
        victoryText.enabled = false;
        bossText2.enabled = false;
        bossText3.enabled = false;
        bossText4.enabled = false;
        bossText5.enabled = false;
        bossText1.enabled = true;
        activeText = bossText1;
        isTextActive = true;
    }

    void Update()
    {
        projTimer++;
        //Makes the boss parent follow the player and rotate, so the cannon looks like it is orbiting the player.
        gameObject.transform.position = roger.transform.position;
        gameObject.transform.Rotate(0, 15 * Time.deltaTime, 0);
        //Handles how long boss dialogue remains on screen.
        if (isTextActive)
        {
            textTimer++;
            if (textTimer > textTimeLength)
            {
                activeText.enabled = false;
                isTextActive = false;
                textTimer = 0f;
            }
        }
        //Handles projectile firing at the player. Get the position of the cannon muzzle and then fires a projectile from there towards the player location. On a cooldown.
        if (projTimer > projCooldown)
        {
            Transform cannonMuzzle = gameObject.transform.GetChild(0).GetChild(0).GetChild(0);
            GameObject bullet = Instantiate(projPrefab, cannonMuzzle.position, Quaternion.identity);
            Vector3 targetVector = new Vector3(roger.transform.position.x - cannonMuzzle.position.x, roger.transform.position.y - cannonMuzzle.position.y, roger.transform.position.z - cannonMuzzle.position.z);
            bullet.GetComponent<Rigidbody>().AddForce(targetVector * projSpeed, ForceMode.Impulse);
            projTimer = 0f;
        }
    }

    //Called by the boss plate triggers. Reduces boss health and triggers corresponding text. Ends game when boss is defeated.
    public void ReduceBossHealth()
    {
        bossHealth--;
        UpdateBossBar();
        if (bossHealth == 3f)
        {
            bossText2.enabled = true;
            activeText = bossText2;
            isTextActive = true;
        }
        else if (bossHealth == 2f)
        {
            bossText3.enabled = true;
            activeText = bossText3;
            isTextActive = true;
        }
        else if (bossHealth == 1f)
        {
            bossText4.enabled = true;
            activeText = bossText4;
            isTextActive = true;
        }
        else
        {
            bossText5.enabled = true;
            activeText = bossText5;
            isTextActive = true;
            Time.timeScale = 0f;
        }
    }

    //Updates the boss health bar to reflect current health.
    void UpdateBossBar()
    {
        RectTransform rt = bossBar.rectTransform;
        rt.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, bossHealth * healthBarChange);
    }    
}
