using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class StartButton : MonoBehaviour
{
    //startボタン
    private Button startButton;
    //HowtoButton
    private Button howToButton;

    // Start is called before the first frame update
    void Start()
    {
        // シーン内のオブジェクトからボタンを取得する
        GameObject startButtonObject = GameObject.Find("StartButton");
        GameObject howToButtonObject = GameObject.Find("HowToButton");

        if (startButtonObject == null)
        {
            //Debug.LogError("StartButton object is not found.");
        }
        else
        {
            startButton = startButtonObject.GetComponent<Button>();
            if (startButton != null)
            {
                startButton.onClick.AddListener(MainScene);
            }
        }

        if (howToButtonObject == null)
        {
            //Debug.LogError("HowToButton object is not found.");
        }
        else
        {
            howToButton = howToButtonObject.GetComponent<Button>();
            if (howToButton != null)
            {
                howToButton.onClick.AddListener(howToScene);
            }
        }

        // ハイスコアテキストの確認
        // if (highScoreText == null)
        //{
        //Debug.LogError("HighScoreText is not assigned in the inspector.");
        //}
        //else
        //{
        // ハイスコアを読み込む
        //    int highScore = PlayerPrefs.GetInt(GameManager.highScoreKey, 0);
        // 読み込んだハイスコアを表示
        //    highScoreText.text = "High Score: " + highScore.ToString();
        //}
    }

    // Update is called once per frame
    void Update()
    {

    }

    // MainSceneを読み込むメソッド
    public void MainScene()
    {
        SceneManager.LoadScene("MainScene");
    }

    public void howToScene()
    {
        SceneManager.LoadScene("HowToScene");
    }

    public void titleScene()
    {
        SceneManager.LoadScene("TitleScene");
    }

    //ハイスコアをリセットするメソッド
    // public void highScoreReset()
    //{
    //   Debug.Log("Reset button clicked");
    // 新しいスコアをハイスコアとして保存
    //  PlayerPrefs.SetInt(GameManager.highScoreKey, 0);
    // PlayerPrefs.Save();

    //初期化したハイスコアを読み込む
    //int highScore = PlayerPrefs.GetInt(GameManager.highScoreKey, 0);
    // ハイスコア表示を更新する
    //highScoreText.text = "High Score: " + highScore.ToString();
    //}

}
