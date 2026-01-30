using UnityEngine;

public class NikuManager : MonoBehaviour
{
    public GameManager gameManager; // ゲームオブジェクト
    public GameObject TongNiku; // トングが持っている生肉（オブジェクト）
    public bool TongNikuJudge; // トングが持っている生肉（判定用）
    public GameObject niku1Prefab; // 生肉
    public GameObject niku2Prefab; // こんがり肉
    public GameObject niku3Prefab; // 焦げ肉
    public GameObject niku4Prefab; // ゴミカス肉
    public GameObject parent;

    // Update文内での肉の接触状態判別用変数
    public bool NamaNiku = false;
    public bool YakiNiku = false;
    public bool KogeNiku = false;
    public bool GomiNiku = false;

    // 生肉を火鉢に設置する際の座標リスト
    private Vector2[] positions = new Vector2[]
    {
        new Vector2(-6.59f, 2.78f),
        new Vector2(-6.64f, -2.98f),
        new Vector2(-9.3f, 0.14f),
        new Vector2(-3.54f, -0.03f)
    };

    private bool[] positionFlags = new bool[4]; // 各位置に肉が配置されているかどうかのフラグ
    private float[] timers = new float[4]; // 各位置に置かれた肉の経過時間を管理する配列
    private int[] steps = new int[4]; // 各位置の肉の焼き具合のステップを管理する配列
    private GameObject[] nikuObjects = new GameObject[4]; // 各位置に配置された肉オブジェクトを管理する配列

    // テキストオブジェクトを格納する変数
    public GameObject FivePoints;
    public GameObject MinasFivePoints;
    public GameObject MinasOnePoint;
    public GameObject MinasPointFivePoints;

    void Start()
    {
        // トングが何も持っていない状態にする。
        TongNikuJudge = false; 

        // GameManagerオブジェクトを見つける
        GameObject gameManagerObject = GameObject.Find("GameManager");
        
        if (gameManagerObject != null)
        {
            gameManager = gameManagerObject.GetComponent<GameManager>();
        }
        else
        {
            Debug.LogError("GameManagerオブジェクトが見つかりません。");
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        
        // 衝突した位置によって得点を計算
        float scoreValue = CalculateScore(other.gameObject.tag);       

        // 衝突した位置に応じて適切なUIテキストを表示
        GameObject scoreTextPrefab = GetScoreTextPrefab(scoreValue);

        // scoreTextPrefabがnullでないことを確認する
        if (scoreTextPrefab != null)
        {
            // 衝突した位置を取得
            Vector2 hitPoint = other.transform.position;

            // 衝突した位置に得点を表示
            GameObject scoreText = Instantiate(scoreTextPrefab, parent.transform);//修正点①
            //衝突位置の修正
            scoreText.transform.position = hitPoint;//修正点②
            
            // 得点を表示
            //scoreText.GetComponent<UnityEngine.UI.Text>().text = "+" + scoreValue.ToString();

            /* アニメーションを再生
            Animator animator = scoreText.GetComponent<Animator>();
            if (animator != null)
            {
                animator.Play("ScoreMove");
            }*/

            // 2秒後にUIテキストを破棄
            Destroy(scoreText, 2f);
        }
        else
        {
            Debug.Log("scoreTextPrefab is null");
        }

        // 皿の上の生肉にトングが触れていてトングが何も持っていなかったらトングに肉を持たせる。
        if (other.CompareTag("nikuPrefab0") && TongNikuJudge == false)
        {
            Invoke("ActivateTongNiku", 0.5f); // 0.5秒後にトングに肉を持たせる
        }
        // トングが火鉢の上にあって、トングが肉を掴んでいたら処理する。
        else if (other.CompareTag("PlaceToBake") && TongNikuJudge == true)
        {
            // TongNikuオブジェクトがアクティブなら非アクティブにする
            if (TongNiku != null && TongNiku.activeSelf)
            {
                Invoke("DeactivateTongNiku", 0.5f); // 0.5秒後にトングから肉を離す
            }
        }

        // update文内で使用する条件判定用の値を取得する
        if (other.CompareTag("niku1Prefab") && TongNikuJudge == false)
        {
            // 肉の状態の点数をスコアに加算する。
            gameManager.AddPoint(-0.5f);

            Destroy(other.gameObject); // トングが接触した肉を削除
        }
        else if (other.CompareTag("niku2Prefab") && TongNikuJudge == false)
        {
            // 肉の状態の点数をスコアに加算する。
            gameManager.AddPoint(5.0f);

            Destroy(other.gameObject); // トングが接触した肉を削除
        }
        else if (other.CompareTag("niku3Prefab") && TongNikuJudge == false)
        {
            // 肉の状態の点数をスコアに加算する。
            gameManager.AddPoint(-1.0f);
   
            Destroy(other.gameObject); // トングが接触した肉を削除
        }
        else if (other.CompareTag("niku4Prefab") && TongNikuJudge == false)
        {
            // 肉の状態の点数をスコアに加算する。
            gameManager.AddPoint(-5.0f);
  
            Destroy(other.gameObject); // トングが接触した肉を削除
        }
        // スコアが変化したのでUIを更新する
        gameManager.UpdateScoreDisplay();
    }
    //トングに生肉を持たせる判定
    private void ActivateTongNiku()
    {
        TongNiku.SetActive(true); // トングに生肉を持たせる
        TongNikuJudge = true; // トングが肉を持っていると判定
    }
    //トングから肉を放す判定
    private void DeactivateTongNiku()
    {
        TongNiku.SetActive(false); // トングから生肉を離す
        TongNikuJudge = false; // トングが肉を離したと判定
        PlaceNikuPrefab(); // niku1Prefabオブジェクトを配置
    }
    // 火鉢に肉を設置するメソッド
    private void PlaceNikuPrefab()
    {
        for (int i = 0; i < positions.Length; i++)
        {
            // 焼き終わった肉があった場所 or 焼き終わった肉を取った時に焼いた場所のフラグをリセットする。
            if (nikuObjects[i] == null)
            {
                positionFlags[i] = false;
                // タイマーとステップを初期化
                timers[i] = 0f;
                steps[i] = 0;
            }

            // 肉の置かれていない場所を探す
            if (!positionFlags[i])
            {
                // 新しい肉オブジェクトを配置し、配列に保存
                nikuObjects[i] = Instantiate(niku1Prefab, positions[i], Quaternion.identity);
                // 肉の置かれている場所管理フラグを更新
                positionFlags[i] = true;
                // タイマーとステップを初期化
                timers[i] = 0f;
                steps[i] = 0;
                break;
            }
        }
    }

    private void Update()
    {

        for (int i = 0; i < nikuObjects.Length; i++)
        {
            if (nikuObjects[i] != null)
            {
                // 経過時間を更新
                timers[i] += Time.deltaTime;

                // 各ステップの経過時間をチェックし、必要なら肉を置き換える
                if (steps[i] == 0 && timers[i] >= 5f)
                {
                    ReplaceNiku(i, niku2Prefab);
                }
                else if (steps[i] == 1 && timers[i] >= 2f)
                {
                    ReplaceNiku(i, niku3Prefab);
                }
                else if (steps[i] == 2 && timers[i] >= 1.5f)
                {
                    ReplaceNiku(i, niku4Prefab);
                }
                else if (steps[i] == 3 && timers[i] >= 1.5f)
                {
                    Destroy(nikuObjects[i]);
                }
            }
        }
    }

    // 肉を新しいプレハブに置き換えるメソッド
    private void ReplaceNiku(int index, GameObject newPrefab)
    {
        // 現在の肉オブジェクトの位置と回転を取得
        Vector3 position = nikuObjects[index].transform.position;
        Quaternion rotation = nikuObjects[index].transform.rotation;
        // 現在の肉オブジェクトを破棄
        Destroy(nikuObjects[index]);
        // 新しいプレハブで肉オブジェクトを置き換え、配列に保存
        nikuObjects[index] = Instantiate(newPrefab, position, rotation);
        // タイマーをリセット
        timers[index] = 0f;
        // ステップを進める。
        steps[index]++;
    }

    // 衝突した位置に応じて得点を計算する
    float CalculateScore(string tag)
    {
        Debug.Log("CalculateScore入っとるで兄弟。");
        // 衝突したオブジェクトのタグに応じて得点を返す
        switch (tag)
        {
            case "niku1Prefab":
                // 生肉だったら-0.5点
                return -0.5f;
            case "niku2Prefab":
                // こんがり肉だったら5点
                return 5.0f;
            case "niku3Prefab":
                // 焦げ肉だったら-1点
                return -1.0f;
            case "niku4Prefab":
                // ゴミくず肉だったら-5点
                return -5.0f;
            default:
                // その他の場合は得点なし
                return 0.0f;
        }
    }

    // 得点に応じてUIを変える
    GameObject GetScoreTextPrefab(float scoreValue)
    {
        Debug.Log("GetScoreTextPrefab入っとるで兄弟。");
        if (scoreValue == -0.5f)
        {
            // -0.5点の場合のUIテキスト
            return MinasPointFivePoints;
        }
        else if (scoreValue == 5.0f)
        {
            // 5点の場合のUIテキスト
            return FivePoints;
        } 
        else if (scoreValue == -1.0f)
        {
            // -1点の場合のUIテキスト
            return MinasOnePoint;
        }
        else if (scoreValue == -5.0f)
        {
            // -5点の場合のUIテキスト
            return MinasFivePoints;
        }
        else
        {
            // 0の場合は何も表示しない
            return null;
        }
    }
}
