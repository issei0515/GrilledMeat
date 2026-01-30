using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class GameOverManager : MonoBehaviour
{
    // スコアを表示するUIテキスト
    public TextMeshProUGUI ScoreText;
    //ハイスコアを表示するUIテキスト
    public TextMeshProUGUI highScoreText;
    //最低スコアを表示するUIテキスト
    public TextMeshProUGUI lowestScoreText;

    void Start()
    {
        // ハイスコアを読み込む
        float highScore = PlayerPrefs.GetFloat(GameManager.highScoreKey, 0);
        //最低スコアを読み込む
        float lowestScore = PlayerPrefs.GetFloat(GameManager.lowScoreKey, 0);
        // スコアを代入
        float Score = GameManager.score;

        // ハイスコアを保存
        PlayerPrefs.SetFloat(GameManager.highScoreKey, Score);
        PlayerPrefs.Save();
        //最低スコアの保存
        PlayerPrefs.SetFloat(GameManager.lowScoreKey, Score);
        PlayerPrefs.Save();

        // ハイスコアを表示する
        highScoreText.text = highScore.ToString();
        //最低スコアを表示する
        lowestScoreText.text = lowestScore.ToString();
        // スコアを表示する
        ScoreText.text = Score.ToString();
    }

    // Update is called once per frame
    void Update()
    {

    }
}
