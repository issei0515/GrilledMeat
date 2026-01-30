using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    // タイマーを表示するテキスト
    public TextMeshProUGUI timerText;
    // 初期残り時間
    public float timeRemaining = 120.0f;

    // スコアを表示するUIテキスト
    public TextMeshProUGUI scoreText; 
    // スコアの初期化と宣言
    public static float score = 0.0f;

    // ハイスコアを表示するUIテキスト
    public TextMeshProUGUI highScoreText;
    // ハイスコアの初期化と宣言
    public static float highScore = 0.0f;
    // ハイスコアの保存用キー
    public static string highScoreKey = "HighScore";

    // ロースコアを表示するUIテキスト
    public TextMeshProUGUI lowScoreText;
    // ロースコアの初期化と宣言
    public static float lowScore = float.MaxValue; // 初期値をfloat.MaxValueに設定
    // ロースコアの保存用キー
    public static string lowScoreKey = "LowScore";

    void Start()
    {
        // シーン内のUI要素を取得して設定する
        timerText = GameObject.Find("timerText").GetComponent<TextMeshProUGUI>();
        scoreText = GameObject.Find("scoreText").GetComponent<TextMeshProUGUI>();
        highScoreText = GameObject.Find("highScoreText").GetComponent<TextMeshProUGUI>();
        lowScoreText = GameObject.Find("lowScoreText").GetComponent<TextMeshProUGUI>();

        // UI要素が見つからない場合はエラーを出力する
        if (timerText == null) Debug.LogError("timerTextオブジェクトが見つかりませんでした。");
        if (scoreText == null) Debug.LogError("scoreTextオブジェクトが見つかりませんでした。");
        if (highScoreText == null) Debug.LogError("highScoreTextオブジェクトが見つかりませんでした。");
        if (lowScoreText == null) Debug.LogError("lowScoreTextオブジェクトが見つかりませんでした。");

        // デバッグログで初期化されたスコアとハイスコア、ロースコアを出力
        Debug.Log("【Initialize前】ゲームスタート時のスコア: " + score);
        Debug.Log("【Initialize前】ゲームスタート時のハイスコア: " + highScore);
        Debug.Log("【Initialize前】ゲームスタート時のロースコア: " + lowScore);

        // ゲームを初期化する
        Initialize();

        // デバッグログで初期化されたスコアとハイスコア、ロースコアを出力
        Debug.Log("【Initialize後】ゲームスタート時のスコア: " + score);
        Debug.Log("【Initialize後】ゲームスタート時のハイスコア: " + highScore);
        Debug.Log("【Initialize後】ゲームスタート時のロースコア: " + lowScore);
    }

    void Update()
    {
        if (timeRemaining > 0)
        {
            // 残り時間を減らす
            timeRemaining -= Time.deltaTime;
            // タイマーの表示を更新する
            UpdateTimerDisplay();
        }
        else
        {
            // 残り時間が0になった場合の処理
            Debug.Log("ゲームオーバー時のスコア: " + score);
            // ハイスコアとロースコアを更新する
            UpdateHighScore();
            UpdateLowScore();
            UpdateScoreDisplay();
            // ゲームオーバー処理を呼び出す
            GameOver();
        }
    }

    // タイマーの表示を更新する
    void UpdateTimerDisplay()
    {
        // 残り時間を分と秒に変換
        int minutes = Mathf.FloorToInt(timeRemaining / 60);
        int seconds = Mathf.FloorToInt(timeRemaining % 60);

        // タイマーテキストに時間を表示する
        if (timerText != null)
        {
            timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
        }
    }

    // スコアの表示を更新する
    public void UpdateScoreDisplay()
    {
        // スコアテキストを更新する
        if (scoreText != null)
        {
            scoreText.text = score.ToString();
        }
    }

    // ハイスコアの表示を更新する
    public void UpdateHighScoreDisplay()
    {
        // ハイスコアテキストを更新する
        if (highScoreText != null)
        {
            highScoreText.text = highScore.ToString();
        }
    }

    // ロースコアの表示を更新する
    public void UpdateLowScoreDisplay()
    {
        // ロースコアテキストを更新する
        if (lowScoreText != null)
        {
            lowScoreText.text = lowScore.ToString();
        }
    }

    // ハイスコアをロードする
    public float LoadHighScore()
    {
        // PlayerPrefsからハイスコアをロードする
        return PlayerPrefs.GetFloat(highScoreKey, 0);
    }

    // ロースコアをロードする
    public float LoadLowScore()
    {
        // PlayerPrefsからロースコアをロードする
        return PlayerPrefs.GetFloat(lowScoreKey, float.MaxValue); // 初期値をfloat.MaxValueに設定
    }

    // ゲーム終了時にハイスコアを更新して保存する
    public void UpdateHighScore()
    {
        Debug.Log("現在のスコア: " + score + ", 現在のハイスコア: " + highScore);

        // 現在のスコアがハイスコアを超えていれば、ハイスコアを更新する
        if (score > highScore)
        {
            highScore = score;
            // ハイスコアテキストを更新する
            UpdateHighScoreDisplay();
            Debug.Log("ハイスコアを更新しました：" + highScore);
            // PlayerPrefsにハイスコアを保存する
            PlayerPrefs.SetFloat(highScoreKey, highScore);
            // 変更を保存する
            PlayerPrefs.Save();
            Debug.Log("新しいハイスコアを保存しました: " + highScore);
        }
    }

    // ゲーム終了時にロースコアを更新して保存する
    public void UpdateLowScore()
    {
        Debug.Log("現在のスコア: " + score + ", 現在のロースコア: " + lowScore);

        // 現在のスコアがロースコアよりも小さい場合、ロースコアを更新する
        if (score < lowScore)
        {
            lowScore = score;
            // ロースコアテキストを更新する
            UpdateLowScoreDisplay();
            Debug.Log("ロースコアを更新しました：" + lowScore);
            
            // PlayerPrefsにロースコアを保存する
            PlayerPrefs.SetFloat(lowScoreKey, lowScore);
            // 変更を保存する
            PlayerPrefs.Save();
            Debug.Log("新しいロースコアを保存しました: " + lowScore);
        }
    }

    // ゲームを初期状態に戻す
    private void Initialize()
    {
        // スコアをリセットする
        score = 0.0f;
        //スコアの表示を更新する
        UpdateScoreDisplay();

        // 残り時間を初期値にリセットする
        timeRemaining = 60.0f;
        Debug.Log("初期化時の残り時間: " + timeRemaining);
        
        // ハイスコアをロードする
        highScore = LoadHighScore();
        Debug.Log("初期化時のハイスコア: " + highScore);
        // ハイスコアを表示する
        UpdateHighScoreDisplay();
        
        // ロースコアをロードする
        lowScore = LoadLowScore();
        Debug.Log("初期化時のロースコア: " + lowScore);
        // ロースコアを表示する
        UpdateLowScoreDisplay();
    }

    // スコアを加算する
    public void AddPoint(float point)
    {
        score += point;
        // スコアの表示を更新する
        UpdateScoreDisplay();
    }

    // ゲームオーバー処理
    public void GameOver()
    {
        // ゲームオーバー画面に遷移する
        SceneManager.LoadScene("GameOver");
    }
}
