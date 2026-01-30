using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class titleManager : MonoBehaviour
{
    //ハイスコア表示用テキスト
    public TextMeshProUGUI highScoreText;

    void Start()
    {
        // ハイスコアを読み込む
        float highScore = PlayerPrefs.GetFloat(GameManager.highScoreKey, 0);
        // 数値を文字列に変換してテキストに代入する
        highScoreText.text = highScore.ToString();
    }

    // Update is called once per frame
    void Update()
    {

    }
}
