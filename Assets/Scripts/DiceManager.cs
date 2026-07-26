using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System.Linq;

public class DiceManager : MonoBehaviour
{
    [SerializeField] private List<GameObject> RowOne;
    [SerializeField] private List<GameObject> RowTwo;
    [SerializeField] private List<GameObject> RowThree;
    [SerializeField] private List<GameObject> RowFour;
    [SerializeField] private List<GameObject> RowFive;
    [SerializeField] private TextMeshProUGUI totalText;

    private List<TextMeshProUGUI> RowOneValues = new List<TextMeshProUGUI>();
    private List<TextMeshProUGUI> RowTwoValues = new List<TextMeshProUGUI>();
    private List<TextMeshProUGUI> RowThreeValues = new List<TextMeshProUGUI>();
    private List<TextMeshProUGUI> RowFourValues = new List<TextMeshProUGUI>();
    private List<TextMeshProUGUI> RowFiveValues = new List<TextMeshProUGUI>();
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        DisableAll();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public int RollTheDice(int numDice, bool highRollReward, bool pityRoll)
    {
        DisableAll();
        int[] numDiceInRows = NumToDiceRows(numDice);
        
        List<TextMeshProUGUI> enabledValueText = new List<TextMeshProUGUI>();
        for (int i = 0; i < numDiceInRows[0]; i++)
        {
            RowOne[i].SetActive(true);
            enabledValueText.Add(RowOneValues[i]);
        }
        for (int i = 0; i < numDiceInRows[1]; i++)
        {
            RowTwo[i].SetActive(true);
            enabledValueText.Add(RowTwoValues[i]);
        }
        for (int i = 0; i < numDiceInRows[2]; i++)
        {
            RowThree[i].SetActive(true);
            enabledValueText.Add(RowThreeValues[i]);
        }
        for (int i = 0; i < numDiceInRows[3]; i++)
        {
            RowFour[i].SetActive(true);
            enabledValueText.Add(RowFourValues[i]);
        }
        for (int i = 0; i < numDiceInRows[4]; i++)
        {
            RowFive[i].SetActive(true);
            enabledValueText.Add(RowFiveValues[i]);
        }

        int[] randomNumbers = GenerateRandomNumbers(numDice);

        for (int i = 0; i < numDice; i++)
        {
            if (randomNumbers[i] < 10 && pityRoll)
            {
                randomNumbers[i] = 10;
            }
            if (randomNumbers[i] > 16 && highRollReward)
            {
                randomNumbers[i] = 30;
            }
        }

        for (int i = 0; i < enabledValueText.Count; i++)
        {
            enabledValueText[i].text = $"{randomNumbers[i]}";
        }

        totalText.text = $"Total: {randomNumbers.Sum()}";

        return randomNumbers.Sum();
    }

    int[] NumToDiceRows(int numDice)
    {
        int[] result = new int[5];
        result[0] = Mathf.Max(0, numDice - 14); 
        result[1] = Mathf.Min(4, Mathf.Max(0, numDice - 3)); 
        result[2] = Mathf.Min(3, numDice); 
        result[3] = Mathf.Min(4, Mathf.Max(0, numDice - 7)); 
        result[4] = Mathf.Min(3, Mathf.Max(0, numDice - 11)); 
        return result;
    }

    int[] GenerateRandomNumbers(int numDice)
    {
        int[] result = new int[numDice];
        for (int i = 0; i < numDice; i++)
        {
            result[i] = Mathf.FloorToInt(UnityEngine.Random.Range(1, 21));
        }
        return result;
    }

    void DisableAll()
    {
        totalText.text = "";
        foreach (GameObject die in RowOne)
        {
            die.SetActive(false);
            RowOneValues.Add(die.transform.GetChild(0).GetComponent<TextMeshProUGUI>());
        }
        foreach (GameObject die in RowTwo)
        {
            die.SetActive(false);
            RowTwoValues.Add(die.transform.GetChild(0).GetComponent<TextMeshProUGUI>());
        }
        foreach (GameObject die in RowThree)
        {
            die.SetActive(false);
            RowThreeValues.Add(die.transform.GetChild(0).GetComponent<TextMeshProUGUI>());
        }
        foreach (GameObject die in RowFour)
        {
            die.SetActive(false);
            RowFourValues.Add(die.transform.GetChild(0).GetComponent<TextMeshProUGUI>());
        }
        foreach (GameObject die in RowFive)
        {
            die.SetActive(false);
            RowFiveValues.Add(die.transform.GetChild(0).GetComponent<TextMeshProUGUI>());
        }
    }
}
