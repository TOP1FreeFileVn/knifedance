using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.SceneManagement;

public class EnemySpawn : MonoBehaviour
{
    public GameObject[] Enemies;
    public GameObject[] TextPrefab;
    public Transform[] RanPos;
    public float TimeLimt = 30f;
    public GameObject WinUI;
    public float m = 1;
    float timer = 0f;
    bool up = true;
    public TextMeshProUGUI txt;
    public float score = 0;
    public TextMeshProUGUI sum;
    // Start is called before the first frame update
    void Start()
    {
        txt.text = "Score: "+ score.ToString();
    }

    // Update is called once per frame
    void Update()
    {
        GameObject[] t = GameObject.FindGameObjectsWithTag("Enemy");
        timer += Time.deltaTime;
        if (TimeLimt >= 0 && timer >= m)
        {
            SpawnEnemy();
            timer = 0;
        } 
        if(TimeLimt <= 15 && up)
        {
            m /= 2;
            up = false;

        }
        TimeLimt -= Time.deltaTime;
        if(t.Length == 0 && TimeLimt <= 3)
        {

            Invoke("Win", 1f);
            if (score >= 85) sum.text = "A";
            if (score >= 75 && score < 85) sum.text = "B";
            else if (score < 75) sum.text = "C";
            Debug.Log(score);
            
        }
        
    }
    void SpawnEnemy()
    {
        int rPos = Random.Range(0, RanPos.Length);
        int rEne = Random.Range(0, Enemies.Length);
        GameObject enemy = Instantiate(Enemies[rEne], RanPos[rPos].position, Quaternion.identity);
    }
    public void EarnPoint()
    {
        score += 1;
        txt.text = "Score: " + score.ToString();
    }
    public void EarnPointPerfect()
    {
        score += 2;
        txt.text = "Score: " + score.ToString();
    }
    void Win()
    {
        WinUI.SetActive(true);
    }
    public void PlayAgain()
    {
        UnityEngine.SceneManagement.Scene scene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(scene.name);
    }
}
