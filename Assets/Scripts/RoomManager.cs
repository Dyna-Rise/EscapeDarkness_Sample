using JetBrains.Annotations;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;
using UnityEngine.AI;

public class RoomManager : MonoBehaviour
{
    public static int[] doorsPositionNumber = { 0, 0, 0 }; //各入口の配置

    public static int key1PositionNumber; //鍵1の配置

    public GameObject[] items = new GameObject[5]; //アイテム
    public static int[] itemsPositionNumber = {0,0,0,0,0}; //アイテムの配置

    //メッセージのセット配列
    public MessageData[] messages;

    //プレハブ
    public GameObject room;
    public GameObject dummyDoor;
    public GameObject key;

    //初回配置かどうか
    static bool positioned = false;

    public static string toRoomNumber = "fromRoom1";

    GameObject player;

    private void Awake()
    {
        player = GameObject.FindGameObjectWithTag("Player");

        if (!positioned)
        {
            //初期配置の開始
            StartDoorsPosition(); //ドアの配置
            StartKeysPosition(); //キーの配置
            StartItemsPosition(); //アイテム（お札、ドリンク）
            positioned = true; //初期配置完了

        }
        else
        {
            LoadDoorsPosition(); //ドア配置の再現
            LoadKeysPosition(); //キー達の配置
            LoadItemsPosition(); //アイテム配置の再現

            //プレイヤー配置
            PlayerPosition();
        }

    }

    //ドアの初期配置
    void StartDoorsPosition()
    {
        //全スポットの取得
        GameObject[] roomSpots = GameObject.FindGameObjectsWithTag("RoomSpot");

        //入口の配置数分だけ繰り返し
        for (int i = 0; i < doorsPositionNumber.Length; i++)
        {
            int rand;
            bool unique;
            do
            {
                unique = true; //問題なければユニークのままwhileを抜ける
                rand = Random.Range(1, (roomSpots.Length + 1)); //1番～スポット数の番号取得
                foreach (int numbers in doorsPositionNumber) //配列の数だけチェック
                {
                    //重複していたらユニークではなくなる
                    if (numbers == rand)
                    {
                        unique = false;
                        break;
                    }
                }
            } while (!unique); //ユニークじゃないなら繰り返しランダム取得

            //全スポットでチェック
            foreach (GameObject spots in roomSpots)
            {
                //もしランダム取得とスポット番号が一致したら
                if (spots.GetComponent<RoomSpot>().spotNum == rand)
                {
                    //ルームを生成
                    GameObject obj = Instantiate(
                        room,
                        spots.transform.position,
                        Quaternion.identity
                        );
                    doorsPositionNumber[i] = rand; //どのスポット番号に配置されたかを配列に記憶させる
                    //ルーム情報の初期設定
                    DoorSetting(obj, ("fromRoom" + (i + 1)), ("Room" + (i + 1)), "Main", false, DoorDirection.down, messages[i]);
                }
            }
        }

        //ダミー扉の配置
        foreach (GameObject spots in roomSpots)
        {
            bool match = false;

            //すでにドア設置済みかチェック
            foreach (int doorsNum in doorsPositionNumber)
            {
                //もしドア番号とスポット番号が一致したら
                if (spots.GetComponent<RoomSpot>().spotNum == doorsNum)
                {
                    match = true; //一致している
                    break;
                }
            }
            //チェックしても一致していないのであればダミー生成
            if (!match)　Instantiate(dummyDoor, spots.transform.position, Quaternion.identity);
        }

    }

    //キーの初期配置
    void StartKeysPosition()
    {
        //全スポットの取得
        GameObject[] keySpots = GameObject.FindGameObjectsWithTag("KeySpot");


        int rand = Random.Range(1, (keySpots.Length + 1)); //1番～スポット数の番号取得

        //全スポットでチェック
        foreach (GameObject spots in keySpots)
        {
            //もしランダム取得とスポット番号が一致したら
            if (spots.GetComponent<KeySpot>().spotNum == rand)
            {
                Debug.Log(spots.GetComponent<KeySpot>().spotNum);
                //キー1を生成
                Instantiate(
                    key,
                    spots.transform.position,
                    Quaternion.identity
                    );
                key1PositionNumber = rand; //どのスポット番号に配置されたかを配列に記憶させる
            }
        }

        //キー2，キー3の生成
        GameObject keySpot;
        GameObject obj;

        //スポットの取得
        keySpot = GameObject.FindGameObjectWithTag("KeySpot2");
        //キー2を生成
        obj = Instantiate(key, keySpot.transform.position, Quaternion.identity);
        //key属性の変更
        obj.GetComponent<KeyData>().keyType = KeyType.key2;

        //スポットの取得
        keySpot = GameObject.FindGameObjectWithTag("KeySpot3");
        //キー2を生成
        obj = Instantiate(key, keySpot.transform.position, Quaternion.identity);
        //key属性の変更
        obj.GetComponent<KeyData>().keyType = KeyType.key3;
    }

    //アイテムの初期配置
    void StartItemsPosition()
    {
        //全スポットの取得
        GameObject[] itemSpots = GameObject.FindGameObjectsWithTag("ItemSpot");

        //アイテムの数分だけ繰り返し
        for (int i = 0; i < itemsPositionNumber.Length; i++)
        {
            int rand;
            bool unique;
            do
            {
                unique = true; //問題なければユニークのままwhileを抜ける
                rand = Random.Range(1, (itemSpots.Length + 1)); //1番～スポット数の番号取得
                foreach (int numbers in itemsPositionNumber) //配列の数だけチェック
                {
                    //重複していたらユニークではなくなる
                    if (numbers == rand)
                    {
                        unique = false;
                        break;
                    }
                }
            } while (!unique); //ユニークじゃないなら繰り返しランダム取得

            //全スポットでチェック
            foreach (GameObject spots in itemSpots)
            {
                //もしランダム取得とスポット番号が一致したら
                if (spots.GetComponent<ItemSpot>().spotNum == rand)
                {
                    //ルームを生成
                    GameObject obj = Instantiate(
                        items[i],
                        spots.transform.position,
                        Quaternion.identity
                        );

                    itemsPositionNumber[i] = rand; //どのスポット番号に配置されたかを配列に記憶させる                            
                    //番号付与
                    if (obj.CompareTag("Bill")) //アイテムがBillなら
                    {
                        obj.GetComponent<BillData>().itemNum = i;
                    }
                    else //アイテムがDrinkなら
                    {
                        obj.GetComponent<DrinkData>().itemNum = i;
                    }
                }
            }
        }
    }

    //ドアたちの配置の再現
    void LoadDoorsPosition()
    {
        //全スポットの取得
        GameObject[] roomSpots = GameObject.FindGameObjectsWithTag("RoomSpot");

        //入口の配置数分だけ繰り返し
        for (int i = 0; i < doorsPositionNumber.Length; i++)
        {
            //全スポットでチェック
            foreach (GameObject spots in roomSpots)
            {
                //もしランダム取得とスポット番号が一致したら
                if (spots.GetComponent<RoomSpot>().spotNum == doorsPositionNumber[i])
                {
                    //ルームを生成
                    GameObject obj = Instantiate(
                        room,
                        spots.transform.position,
                        Quaternion.identity
                        );
                    DoorSetting(obj, ("fromRoom" + (i + 1)), ("Room" + (i + 1)), "Main", GameManager.doorsOenedState[i], DoorDirection.down, messages[i]);
                }
            }
        }

        //ダミー扉の配置
        foreach (GameObject spots in roomSpots)
        {
            bool match = false;

            //すでにドア設置済みかチェック
            foreach (int doorsNum in doorsPositionNumber)
            {
                //もしドア番号とスポット番号が一致したら
                if (spots.GetComponent<RoomSpot>().spotNum == doorsNum)
                {
                    match = true; //一致している
                    break;
                }
            }
            //チェックしても一致していないのであればダミー生成
            if (!match) Instantiate(dummyDoor, spots.transform.position, Quaternion.identity);
        }
    }

    //ルーム情報の設定メソッド
    void DoorSetting(GameObject obj, string roomName, string nextRoomName, string sceneName, bool openedDoor, DoorDirection direction, MessageData message)
    {
        RoomData roomData = obj.GetComponent<RoomData>();
        roomData.roomName = roomName;
        roomData.nextRoomName = nextRoomName;
        roomData.nextScene = sceneName;
        roomData.openedDoor = openedDoor;
        roomData.direction = direction;

        roomData.message = message;

        roomData.DoorOpenCheck();
    }

    //キーたちの配置の再現
    void LoadKeysPosition()
    {
        //キー1をまだ未取得だったら
        if (!GameManager.keysPickedState[0])
        {
            //全スポットの取得
            GameObject[] keySpots = GameObject.FindGameObjectsWithTag("KeySpot");

            //全スポットでチェック
            foreach (GameObject spots in keySpots)
            {
                //もしランダム取得とスポット番号が一致したら
                if (spots.GetComponent<KeySpot>().spotNum == key1PositionNumber)
                {
                    //キー1を生成
                    GameObject obj = Instantiate(
                        key,
                        spots.transform.position,
                        Quaternion.identity
                        );
                }
            }
        }

        //キー2の抹消
        if (!GameManager.keysPickedState[1])
        {
            //スポットの取得
            GameObject keySpot = GameObject.FindGameObjectWithTag("KeySpot2");
            //キー2を生成
            GameObject obj = Instantiate(key,keySpot.transform.position,Quaternion.identity);
            //key属性の変更
            obj.GetComponent<KeyData>().keyType = KeyType.key2;
        }

        //キー3の抹消
        if (!GameManager.keysPickedState[2])
        {
            //スポットの取得
            GameObject keySpot = GameObject.FindGameObjectWithTag("KeySpot3");
            //キー2を生成
            GameObject obj = Instantiate(key, keySpot.transform.position, Quaternion.identity);
            //key属性の変更
            obj.GetComponent<KeyData>().keyType = KeyType.key3;
        }
    }

    //アイテムたちの配置の再現
    void LoadItemsPosition()
    {
        //全スポットの取得
        GameObject[] itemSpots = GameObject.FindGameObjectsWithTag("ItemSpot");

        //アイテムの配置数分だけ繰り返し
        for (int i = 0; i < itemsPositionNumber.Length; i++)
        {
            //全スポットでチェック
            foreach (GameObject spots in itemSpots)
            {
                //もしランダム取得とスポット番号が一致したら
                if (spots.GetComponent<ItemSpot>().spotNum == itemsPositionNumber[i])
                {
                    //未取得であれば
                    if (GameManager.itemsPickedState[i])
                    { 
                    //ルームを生成
                    GameObject obj = Instantiate(
                        items[i],
                        spots.transform.position,
                        Quaternion.identity
                        );

                        //番号付与
                        if (obj.CompareTag("Bill")) //アイテムがBillなら
                        {
                            obj.GetComponent<BillData>().itemNum = i;
                        }
                        else //アイテムがDrinkなら
                        {
                            obj.GetComponent<DrinkData>().itemNum = i;
                        }
                    }
                }
            }
        }

    }

    //Playerの立ち位置
    void PlayerPosition()
    {
        GameObject[] roomDatas = GameObject.FindGameObjectsWithTag("Room");
        foreach (GameObject rooms in roomDatas)
        {
            RoomData r = rooms.GetComponent<RoomData>();
            if (r.roomName == toRoomNumber)
            {
                float posY = 1.5f;
                if (r.direction == DoorDirection.down)
                {
                    posY = -1.5f;
                }
                player.transform.position = new Vector2(
                    rooms.transform.position.x,
                    rooms.transform.position.y + posY
                );
                break;
            }
        }
    }

}
