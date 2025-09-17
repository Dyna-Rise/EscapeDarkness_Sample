using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIController : MonoBehaviour
{
    public TextMeshProUGUI key1Text;
    public TextMeshProUGUI key2Text;
    public TextMeshProUGUI key3Text;
    public TextMeshProUGUI billText;

    public Slider playerHP;

    int currentKey1Count;
    int currentKey2Count;
    int currentKey3Count;
    int currentBillCount;
    int currentHPCount;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentKey1Count = GameManager.key1;
        currentKey2Count = GameManager.key2;
        currentKey3Count = GameManager.key3;
        currentBillCount = GameManager.bill;
        currentHPCount = GameManager.playerHP;

        key1Text.text = currentKey1Count.ToString();
        key2Text.text = currentKey2Count.ToString();
        key3Text.text = currentKey3Count.ToString();
        billText.text = currentBillCount.ToString();
        playerHP.value = currentHPCount;
    }

    // Update is called once per frame
    void Update()
    {
        if (currentKey1Count != GameManager.key1)
        {
            currentKey1Count = GameManager.key1;
            key1Text.text = currentKey1Count.ToString();
        }

        if (currentKey2Count != GameManager.key2)
        {
            currentKey2Count = GameManager.key2;
            key2Text.text = currentKey2Count.ToString();
        }

        if (currentKey3Count != GameManager.key3)
        {
            currentKey3Count = GameManager.key3;
            key3Text.text = currentKey3Count.ToString();
        }

        if (currentBillCount != GameManager.bill)
        {
            currentBillCount = GameManager.bill;
            billText.text = currentBillCount.ToString();
        }

        if (currentHPCount != GameManager.playerHP)
        {
            currentHPCount = GameManager.playerHP;
            playerHP.value = currentHPCount;
        }

        Debug.Log("マスター" + GameManager.playerHP);
        Debug.Log("カレント" + currentHPCount);
    }
}
