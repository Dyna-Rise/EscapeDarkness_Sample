using UnityEngine;

public class EnemyController : MonoBehaviour
{
    public int hp = 10;
    public float speed = 1.0f; //追跡スピード
    public float searchDistance = 4.0f; //探索距離

    //移動に必要
    float axisH, axisV; //横軸、縦軸の値
    Rigidbody2D rbody;

    bool isActive; //追跡モードのフラグ

    public bool onBarrier;

    GameObject player; //プレイヤー情報

    // Start is called before the first frame update
    void Start()
    {
        //Playerオブジェクトの取得
        player = GameObject.FindGameObjectWithTag("Player");
        rbody = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if (GameManager.gameState != GameState.playing) return;

        if (onBarrier) return;

        //プレイヤーがいない時は何もしない
        if (player == null) return;

        //追跡モードだった場合
        if (isActive)
        {
            //プレイヤーの方角をX成分、Y成分で取得
            float dirX = player.transform.position.x - transform.position.x;
            float dirY = player.transform.position.y - transform.position.y;

            //プレイヤーとの差分をもとに角度（ラジアン）を算出
            float angle = Mathf.Atan2(dirY, dirX);

            //長辺を1として数値をおさえた際のXとYを求め直す
            axisH = Mathf.Cos(angle); //X方向
            axisV = Mathf.Sin(angle); //Y方向

            SearchPlayer();
        }
        else
        {
            //索敵
            SearchPlayer();
        }
    }

    void FixedUpdate()
    {
        if (GameManager.gameState != GameState.playing) return;

        if (onBarrier)
        {
            rbody.linearVelocity = new Vector2(0, 0);
            return;
        }

        if (isActive && hp > 0)
            //Updateで求めたX成分、Y成分の値を使って実際に動かす
            rbody.linearVelocity = (new Vector2(axisH, axisV)).normalized * speed;
    }

    //プレイヤーを索敵（距離をはかる）
    void SearchPlayer()
    {
        //エネミーとプレイヤー　2者間の距離
        float d = Vector2.Distance(transform.position, player.transform.position);

        //基準の距離より近ければ
        if (d <= searchDistance)
        {
            isActive = true; //追跡モード
        }
        else
        {
            isActive = false;　//追跡モードOFF
            rbody.linearVelocity = Vector2.zero; //移動をストップ
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Barrier"))
        {
            onBarrier = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Barrier"))
        {
            onBarrier = false;
        }
    }


    private void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireSphere(transform.position, searchDistance);
    }
}
