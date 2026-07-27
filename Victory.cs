using TMPro;
using UnityEngine;

public class Victory : MonoBehaviour
{
    [SerializeField] GameObject victoryText;
    
    void Start()
    {
        //disables the victory text at start
        victoryText.SetActive(false);
    }

    //gg wp on entering victory plate trigger
    private void OnTriggerEnter(Collider other)
    {
        victoryText.SetActive(true);
        Time.timeScale = 0f;
    }
}
