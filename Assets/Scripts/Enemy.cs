using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

public class Enemy : MonoBehaviour
{
    public float speed = 5f;
    EnemySpawn player;
    bool up = true;
    // Start is called before the first frame update
    void Start()
    {
        player = FindAnyObjectByType<EnemySpawn>();
    }

    // Update is called once per frame
    void Update()
    {
        if (player.TimeLimt <= 15 && up)
        {
            speed *= 1.5f;
            up = false;
        }
        transform.Translate(Vector2.left * speed * Time.deltaTime);
    }
}
