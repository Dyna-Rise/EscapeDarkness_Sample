using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("プレイヤーの基礎ステータス")]
    public float playerSpeed = 3.0f;

    float axisH; //横方向の入力状況を管理
    float axisV; //縦方向の入力状況を管理

    // 新しくangleZ変数を追加
    public float angleZ = -90f; //角度

    Rigidbody2D rbody;
    Animator anime;

    public GameObject spotLight; //スポットライト

    bool inDamage = false;  //ダメージ中フラグ

    void Start()
    {
        rbody = GetComponent<Rigidbody2D>();
        anime = GetComponent<Animator>();

        SpotLightCheck();
    }

    void Update()
    {
        //ゲームステータスがプレイング中ではない限りは何もしない
        if (GameManager.gameState != GameState.playing) return;

        Move();
        angleZ = GetAngle();
        Animation();
        Attack();
    }

    void FixedUpdate()
    {
        //ゲームステータスがプレイング中ではない限りは何もしない
        if (GameManager.gameState != GameState.playing)return;

        if (inDamage) //ダメージ中の点滅
        {
            float val = Mathf.Sin(Time.time * 50);// ダメージ中点滅させる

            if (val > 0) gameObject.GetComponent<SpriteRenderer>().enabled = true; // スプライトを表示
            else gameObject.GetComponent<SpriteRenderer>().enabled = false;        // スプライトを非表示

            return; // ダメージ中は操作による移動させない
        }

        rbody.linearVelocity = (new Vector2(axisH, axisV)).normalized * playerSpeed;
    }

    //入手フラグが立っていたらスポットライトをつける
    public void SpotLightCheck()
    {
        if (GameManager.hasSpotLight) spotLight.SetActive(true);
    }

    public void Move()
    {
        axisH = Input.GetAxisRaw("Horizontal");
        axisV = Input.GetAxisRaw("Vertical");        
    }

    public float GetAngle()
    {
        Vector2 fromPt = transform.position; //現在座標
        Vector2 toPt = new Vector2(fromPt.x + axisH, fromPt.y + axisV); //キー入力値に応じた未来の予測座標

        float angle;

        if (axisH != 0 || axisV != 0) //何かしらのキー入力があれば
        {
            //現在のX座標からキー入力をされた分のX座標の差
            float directionX = toPt.x - fromPt.x;
            //現在のY座標からキー入力をされた分のY座標の差
            float directionY = toPt.y - fromPt.y;

            // アークタンジェント　第一引数に高さ(Y)、第二引数に底辺(X)を与えると角度(ラジアン値)が算出される
            float rad = Mathf.Atan2(directionY, directionX);

            // ラジアン値をオイラー値に変換する
            angle = rad * Mathf.Rad2Deg;
        }
        else
        {
            //特にキー入力がなければこれまでの角度を維持
            angle = angleZ;
        }

        return angle; //最終的に決まった角度をメソッド実行の結果として返す
    }

    void Animation()
    {
        if (axisH != 0 || axisV != 0) // 何らかの入力がある場合
        {
            anime.SetBool("run", true);

            if (angleZ > -135f && angleZ < -45f) // 下方向
            {
                anime.SetInteger("direction", 0); // 下向きアニメーション
            }
            else if (angleZ >= -45f && angleZ <= 45f) // 右方向
            {
                anime.SetInteger("direction", 2); // 右向きアニメーション
                transform.localScale = new Vector2(1, 1);
            }
            else if (angleZ > 45f && angleZ < 135f)// 上方向
            {
                anime.SetInteger("direction", 1); // 上向きアニメーション
            }
            else // 左方向
            {
                anime.SetInteger("direction", 3); // 左向きアニメーション
                transform.localScale = new Vector2(-1, 1);
            }
        }
        else // 入力がない場合
        {
            anime.SetBool("run", false);
        }
    }

    public void Attack()
    {
        if (Input.GetButtonDown("Jump"))
        {
            anime.SetTrigger("attack");
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        //相手がEnemyならダメージ
        if (collision.gameObject.tag == "Enemy")
        {
            GetDamage(collision.gameObject); //相手のオブジェクト情報が引数に必要
        }
    }

    // ダメージ発動メソッド
    void GetDamage(GameObject enemy)
    {
        if (GameManager.gameState != GameState.playing) return; //playing以外なら何もしない

        GameManager.playerHP--; // HP を減らす

        if (GameManager.playerHP > 0) //残HPがあれば
        {
            rbody.linearVelocity = new Vector2(0, 0); // まず移動を停止            

            //自分の座標と相手座標の減算をすることで　敵→自分 への方向を取得
            //（正規化により底辺 0.707、高さ 0.707　→ 斜め1 の値に整える）
            Vector3 v = (transform.position - enemy.transform.position).normalized;
            // 敵→自分への方向にキャラを下がらせる　※ノックバックをつくる
            rbody.AddForce(new Vector2(v.x * 4, v.y * 4), ForceMode2D.Impulse);

            inDamage = true; // ダメージフラグを ON
            Invoke("DamageEnd", 0.25f); //0.25秒後にダメージフラグをOFF
        }
        else
        {
            GameOver();　// ゲームオーバー
        }
    }

    void DamageEnd()　// ダメージフラグをOFFにするメソッド　※Invokeで呼ばれる
    {
        inDamage = false;
        gameObject.GetComponent<SpriteRenderer>().enabled = true; //プレイヤーの絵を確実に表示する
    }

    // ゲームオーバー
    void GameOver()
    {
        GameManager.gameState = GameState.gameover;

        // ゲームオーバー演出
        GetComponent<CircleCollider2D>().enabled = false;           // 当たり判定を消す
        rbody.linearVelocity = new Vector2(0, 0);                   // 移動停止
        rbody.gravityScale = 1;                                     // 重力を戻す
        anime.SetTrigger("dead");                               //死亡アニメ開始
        rbody.AddForce(new Vector2(0, 5), ForceMode2D.Impulse);     // プレイヤーを上に少し跳ね上げる
        Destroy(gameObject, 1.0f);                                  // 1 秒後にプレイヤーを消す
    }


}