using UnityEngine;

public class Shooter : MonoBehaviour
{
    PlayerController playerCnt;

    public GameObject billPrefab; //生成されるべき弾丸
    public float shootSpeed = 4.0f; //弾丸の速度 
    public float shootDelay = 0.25f; //発射間隔
    bool inAttack; //攻撃中かどうかのフラグ

    // Start is called before the first frame update
    void Start()
    {
        playerCnt = GetComponent<PlayerController>(); //PlayerControllerを取得
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetButtonDown("Jump")) Shoot(); //キーがおされたら弾丸発射
    }

    //攻撃（お札発射メソッド）
    public void Shoot()
    {
        ////すでに攻撃中であれば何もしない
        if (GameManager.bill <= 0 || inAttack) return;

        GameManager.bill--; //弾を減らす
        inAttack = true; //攻撃中フラグをON

        float angleZ = playerCnt.angleZ; //Playerの角度を取得
        Quaternion bulletRotate = Quaternion.Euler(0, 0, angleZ); //これから生成するお札の角度をセッティング
        //生成してbillObjに情報を格納
        GameObject billObj = Instantiate(billPrefab, transform.position, bulletRotate);

        //angleZと三角関数を使ってVector3のためのx成分とy成分を作っていく
        float x = Mathf.Cos(angleZ * Mathf.Deg2Rad); //角度(ラジアン値)を与える
        float y = Mathf.Sin(angleZ * Mathf.Deg2Rad); //角度(ラジアン値)を与える
        //Zは省略→0が入る
        Vector3 v = new Vector3(x, y).normalized * shootSpeed; //向かうべき方向(正規化)とお札をかけた値が最終的な方向データ

        //生成したお札のRigidbody2D情報を獲得
        Rigidbody2D billRigid = billObj.GetComponent<Rigidbody2D>();
        billRigid.AddForce(v, ForceMode2D.Impulse);

        //攻撃中フラグをOFFにするメソッド　を　時間差で発動
        Invoke("StopAttack", shootDelay);

    }

    //攻撃中フラグをOFFにするメソッド
    void StopAttack()
    {
        inAttack = false;
    }
}
