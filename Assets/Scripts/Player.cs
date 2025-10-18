using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
public class Player : MonoBehaviour
{

    public Transform fPos;
    public Transform sPos;
    public GameObject GameManager;
    private EnemySpawn GM;
    public GameObject WinUI;
    private float timer;
    private Vector2 stablePos;
    public TextMeshProUGUI[] criTi;
    public Canvas canvas;

    // Start is called before the first frame update
    void Start()
    {
        GM = GameManager.GetComponent<EnemySpawn>();
        stablePos.x = fPos.position.x;
        stablePos.y = (fPos.position.y + sPos.position.y) / 2;
        transform.position = stablePos;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
        {
            transform.position = fPos.position;
            transform.rotation = Quaternion.Euler(0,0,45);
            Invoke("Return", 0.2f);
            
        }
        else if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow))
        {
            transform.position = sPos.position;
            transform.rotation = Quaternion.Euler(0,0,-45);
            Invoke("Return", 0.2f);
        }
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Enemy")
        {
            float perfectCheck = (transform.position - collision.transform.position).magnitude;
            if (perfectCheck < 0.68f)
            {
                GM.EarnPointPerfect();
                TextOverlay(1);
            }
            else
            {
                GM.EarnPoint();
                TextOverlay(0);
            }
            Destroy(collision.gameObject);
            
        }
    }
    void Return()
    {
        transform.position = stablePos;
        transform.rotation = Quaternion.Euler(0, 0, 0);
    }
    void TextOverlay(int i)
    {
        Vector3 spawnPos = new Vector3(transform.position.x * 3 / 4, transform.position.y, -2);
        int ranRo = Random.Range(-30, 30);
        TextMeshProUGUI t = Instantiate(criTi[i], spawnPos, Quaternion.Euler(0, 0, ranRo));
        t.transform.SetParent(canvas.transform, false);
    }
    void Win()
    {
        WinUI.SetActive(true);
    }
}
