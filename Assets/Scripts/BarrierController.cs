using UnityEngine;

public class BarrierController : MonoBehaviour
{
    public float deleteTime = 5.0f; //消滅までの時間

    void Start()
    {
        //2秒後にバリア展開してお札消滅
        Destroy(gameObject, deleteTime);
    }
}
