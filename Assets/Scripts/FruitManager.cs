using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class FruitManager : MonoBehaviour
{
    public static FruitManager instance;

    [Header("References")]
    public GameObject[] fruitsPrefab;
    public Transform launcher;
    public Image[] nextFruitImages;
    private int lastFruit = -1;
    private int sameFruitCount = 0;
    public GameObject gameOverpoint;

    [Header("UI References")]
    public TextMeshProUGUI comboText;

    [Header("Settings")]
    public float spawnDelay = 0.7f;

    [Header("Combo Settings")]
    public int currentCombo = 0;
    public float comboResetTime = 1.5f;

    private Coroutine comboCoroutine;

    private List<int> nextFruitIndices = new List<int>();
    private GameObject currentFruit;
    private bool canSpawn = true;

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        if (comboText != null)
            comboText.gameObject.SetActive(false);

        FillQueue();
        SpawnNextFruit();
    }
    void UpdateUI()
    {
        for (int i = 0; i < nextFruitImages.Length; i++)
        {
            if (i + 1 < nextFruitIndices.Count)
            {
                int index = nextFruitIndices[i + 1];

                nextFruitImages[i].sprite =
                    fruitsPrefab[index]
                    .GetComponent<SpriteRenderer>()
                    .sprite;

                nextFruitImages[i].enabled = true;
            }
            else
            {
                nextFruitImages[i].enabled = false;
            }
        }
    }
    float GetBoardFill()
    {
        Fruit[] fruits = FindObjectsOfType<Fruit>();

            float highestY = gameOverpoint.transform.position.y;

        foreach (Fruit fruit in fruits)
        {
            if (fruit.transform.position.y > highestY)
                highestY = fruit.transform.position.y;
        }

        return Mathf.InverseLerp(-4f, 4.5f, highestY);
    }
    int GetWeightedRandomFruitIndex()
    {
        float fill = GetBoardFill();

        int rand = Random.Range(0, 100);
        int result;

        if (fill < 0.4f)
        {
            if (rand < 40) result = 0;
            else if (rand < 70) result = 1;
            else if (rand < 90) result = 2;
            else result = 3;
        }
        else if (fill < 0.7f)
        {
            if (rand < 30) result = 0;
            else if (rand < 60) result = 1;
            else if (rand < 85) result = 2;
            else result = 3;
        }
        else
        {
            if (rand < 45) result = 0;
            else if (rand < 75) result = 1;
            else if (rand < 90) result = 2;
            else result = 3;
        }

        // Aynı meyvenin 3 kez üst üste gelmesini engelle
        if (result == lastFruit)
        {
            sameFruitCount++;

            if (sameFruitCount >= 2)
            {
                do
                {
                    result = Random.Range(0, 4);
                }
                while (result == lastFruit);

                sameFruitCount = 0;
            }
        }
        else
        {
            lastFruit = result;
            sameFruitCount = 0;
        }

        return result;
    
    }

    void FillQueue()
    {
        nextFruitIndices.Clear();

        // 1 aktif + 3 sonraki meyve
        for (int i = 0; i < 4; i++)
        {
            nextFruitIndices.Add(GetWeightedRandomFruitIndex());
        }
    }

   

    public void SpawnNextFruit()
    {
        if (!canSpawn) return;

        int fruitIndex = nextFruitIndices[0];

        currentFruit = Instantiate(
            fruitsPrefab[fruitIndex],
            launcher.position,
            Quaternion.identity
        );

        currentFruit.transform.SetParent(launcher);

        Rigidbody2D rb = currentFruit.GetComponent<Rigidbody2D>();
        rb.simulated = false;

        UpdateUI();
    }

    public void DropFruit()
    {
        if (!canSpawn || currentFruit == null)
            return;

        canSpawn = false;

        currentFruit.transform.SetParent(null);

        Rigidbody2D rb = currentFruit.GetComponent<Rigidbody2D>();
        rb.simulated = true;

        currentFruit = null;

        // Kuyruğu ilerlet
        nextFruitIndices.RemoveAt(0);
        nextFruitIndices.Add(GetWeightedRandomFruitIndex());

        StartCoroutine(SpawnRoutine());
    }

    IEnumerator SpawnRoutine()
    {
        yield return new WaitForSeconds(spawnDelay);

        canSpawn = true;
        SpawnNextFruit();
    }

    public void SpawnMergedFruit(int index, Vector2 pos)
    {
        if (index >= fruitsPrefab.Length)
            return;

        currentCombo++;

        if (comboCoroutine != null)
            StopCoroutine(comboCoroutine);

        comboCoroutine = StartCoroutine(ResetComboRoutine());

        if (currentCombo > 1 && comboText != null)
        {
            comboText.text = "COMBO " + currentCombo;
            comboText.gameObject.SetActive(true);
        }

        int baseScore = (index + 1) * 10;
        int finalScore = baseScore * currentCombo;

        if (Score.instance != null)
        {
            Score.instance.AddScore(finalScore);
        }

        GameObject newFruit = Instantiate(fruitsPrefab[index], pos, Quaternion.identity);

        Rigidbody2D rb = newFruit.GetComponent<Rigidbody2D>();

        Vector2 randomForce = new Vector2(
            Random.Range(-1f, 1f),
            2f
        );

        rb.AddForce(randomForce, ForceMode2D.Impulse);
    }

    IEnumerator ResetComboRoutine()
    {
        yield return new WaitForSeconds(comboResetTime);

        currentCombo = 0;

        if (comboText != null)
            comboText.gameObject.SetActive(false);
    }
}