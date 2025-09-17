using UnityEngine;

public class BillController : MonoBehaviour
{
    public float deleteTime = 2.0f; //発動までの時間
    public GameObject barrier;

    void Start()
    {
        //deleteTime秒後にバリア展開してお札消滅
        Invoke("FieldExpansion", deleteTime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("Enemy"))
        //敵とあたるとバリア展開してお札消滅
        FieldExpansion();
    }

    //バリア展開してお札消滅
    void FieldExpansion()
    {
        Instantiate(barrier, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }

}
