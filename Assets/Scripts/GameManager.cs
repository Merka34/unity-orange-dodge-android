using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{

    public GameObject misil;
    public GameObject coin;
    public float maxX;
    public Transform spawnPoint;
    public float spawnRate;

    bool gameStared = false;
    bool gameOvered = false;

    public GameObject tapText;
    public GameObject logo;
    public TextMeshProUGUI tapTextPro;

    int score = 0;
    int countRespawnCoin = 0;
    int indexMisilRespawn = 0;

    public GameObject gameOver;
    public Button btnRetry;
    public Button btnMenu;
    public GameObject panelScore;
    public GameObject scoredObject;

    public TextMeshProUGUI scoredFinish;
    public TextMeshProUGUI highscore;

    public AudioClip audioCoinPicked;
    public AudioClip audioDead;

    public bool getGameOvered() => gameOvered;
    AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        btnRetry.onClick.AddListener(Retry);
        btnMenu.onClick.AddListener(Menu);
        btnRetry.gameObject.SetActive(false);
        btnMenu.gameObject.SetActive(false);
        gameOver.SetActive(false);
        panelScore.SetActive(false);
        scoredObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {

        if (Input.GetMouseButtonDown(0) && !gameStared && !gameOvered) { 
            StartSpawning();
            gameStared = true;
            tapText.SetActive(false);
            logo.SetActive(false);
        }
        
    }
   
    public void GameOver()
    {
        int highScore = PlayerPrefs.GetInt("Highscore", 0);
        audioSource.clip = audioDead;
        audioSource.Play();
        if (highScore == 0 || score>highScore)
        {
            highscore.text = score.ToString();
        }
        else
        {
            highscore.text = highScore.ToString();
        }
        scoredFinish.text = score.ToString();
        gameStared = false;
        gameOvered = true;
        CancelInvoke(nameof(SpawnMisil));
        gameOver.SetActive(true);
        btnRetry.gameObject.SetActive(true);
        btnMenu.gameObject.SetActive(true);
        panelScore.SetActive(true);
        scoredObject.SetActive(false);
        if(score>=highScore) PlayerPrefs.SetInt("Highscore", score);
    }


    private void StartSpawning()
    {
        InvokeRepeating("SpawnMisil", 0.5f, spawnRate);
        scoredObject.SetActive(true);
    }

    public void AddCoin()
    {
        score = score + 5;
        tapTextPro.text = score.ToString();
        audioSource.clip = audioCoinPicked;
        audioSource.Play();
    }


    private void SpawnMisil()
    {
        if(countRespawnCoin == 0)
        {
            countRespawnCoin = Random.Range(3, 8);
        }
        Vector3 spawnPos = spawnPoint.position;
        spawnPos.x = Random.Range(-maxX, maxX);
        GameObject misilCreated = Instantiate(misil, spawnPos, Quaternion.identity);
        misilCreated.transform.rotation = Quaternion.Euler(0f, 0f, 90f);
        score++;
        tapTextPro.text = score.ToString();
        if (indexMisilRespawn >= countRespawnCoin) { 
            indexMisilRespawn = 0;
            countRespawnCoin = Random.Range(3, 8);
            SpawnCoin();
        }
        indexMisilRespawn++;
    }

    public void Menu()
    {
        SceneManager.LoadScene("Game");
    }

    public void Retry()
    {
        score = 0;
        gameOvered = false;
        StartSpawning();
        gameStared = true;
        gameOver.SetActive(false);
        btnRetry.gameObject.SetActive(false);
        btnMenu.gameObject.SetActive(false);
        panelScore.SetActive(false);
        scoredObject.GetComponent<TextMeshProUGUI>().text = 0+"";
        scoredObject.SetActive(true);
        GameObject[] misils = GameObject.FindGameObjectsWithTag("Misil");
        foreach (GameObject misil in misils) {
            Destroy(misil);
        }
    }

    private void SpawnCoin()
    {
        Vector3 spawnPos = spawnPoint.position;
        //spawnPos.y = spawnPos.y + 50;
        spawnPos.x = Random.Range(-maxX, maxX);
        Instantiate(coin, spawnPos, Quaternion.identity);
    }
}
