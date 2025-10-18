using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class FadeOutLetter : MonoBehaviour
{
    float duration = 1f;
    float timer = 0f;
    Color t;
    // Start is called before the first frame update
    void Start()
    {
        t = GetComponent<TextMeshProUGUI>().color;
    }
    // Update is called once per frame
    void Update()
    {

        timer += Time.deltaTime;
        Color c = t;
        c.a = Mathf.Lerp(1f, 0f, timer / duration);
        GetComponent<TextMeshProUGUI>().color = c;
        if (timer > 3f) Destroy(gameObject);
    }
}
