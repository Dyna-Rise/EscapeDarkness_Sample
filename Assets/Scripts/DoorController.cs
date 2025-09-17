using System.Collections;
using TMPro;
using UnityEngine;

public class DoorController : MonoBehaviour
{
    public RoomData roomData;
    MessageData message;

    //ボタン判定
    bool isPlayerInRange; // プレイヤーがドアの範囲内にいるか
    bool isTalking;       // 会話中かどうか
    bool canPressE;       // Eキーを押せる状態かどうか

    //対象UI
    GameObject canvas;
    GameObject talkPanel;
    TextMeshProUGUI nameText;
    TextMeshProUGUI messageText;

    void Start()
    {        
        //親にセッティングされたメッセージデータを取得
        message = roomData.message;

        canvas = GameObject.FindGameObjectWithTag("Canvas");
        talkPanel = canvas.transform.Find("TalkPanel").gameObject;
        nameText = talkPanel.transform.Find("NameText").GetComponent<TextMeshProUGUI>();
        messageText = talkPanel.transform.Find("MessageText").GetComponent<TextMeshProUGUI>();
    }

    private void Update()
    {
        if (isPlayerInRange && !isTalking && Input.GetKeyDown(KeyCode.E))
        {
            StartConversation();
        }
    }

    //最初に調べると発動するメソッド
    void StartConversation()
    {
        isTalking = true;　//トーク中
        GameManager.gameState = GameState.talk; //ゲームステータスもtalkに　

        talkPanel.SetActive(true); //トークパネルを表示
        nameText.text = message.msgArray[0].name; //メッセージの名前を表示
        messageText.text = message.msgArray[0].message; //メッセージの本文を表示
        
        Time.timeScale = 0f; // トーク中はゲーム時間を停止

        StartCoroutine(TalkProcess()); //ゲーム停止中に次のトークに進むためのコルーチン
    }

    //ゲーム停止中に次のトークに進むためのコルーチン
    IEnumerator TalkProcess()
    {
        // Time.timeScaleが0の場合、WaitForSecondsは機能しないため、
        // 入力フラッシュのためにTime.unscaledDeltaTimeを使用する
        canPressE = false; //Eは押せない ※すぐに反応しないように
        yield return new WaitForSecondsRealtime(0.1f); // 0.1秒の待ち
        canPressE = true; //Eが押せるようになる

        yield return WaitForKeyPress(KeyCode.E);
        canPressE = false;

        bool nextTalk = false;

        switch (roomData.roomName)
        {
            case "fromRoom1":
                if (GameManager.key1 > 0)
                {
                    GameManager.key1--;
                    nextTalk = true;
                    GameManager.doorsOenedState[0] = true;
                }
                break;
            case "fromRoom2":
                if (GameManager.key2 > 0)
                {
                    GameManager.key2--;
                    nextTalk = true;
                    GameManager.doorsOenedState[1] = true;
                }
                break;
            case "fromRoom3":
                if (GameManager.key3 > 0)
                {
                    GameManager.key3--;
                    nextTalk = true;
                    GameManager.doorsOenedState[2] = true;
                }
                break;
        }

        if (nextTalk)
        {
            nameText.text = message.msgArray[1].name;
            messageText.text = message.msgArray[1].message;

            canPressE = false;
            yield return new WaitForSecondsRealtime(0.1f); // フラッシュを防止
            canPressE = true;

            yield return WaitForKeyPress(KeyCode.E);
            canPressE = false;

            roomData.openedDoor = true;
            roomData.DoorOpenCheck();
        }

        EndConversation();
    }

    // Eキーが押されるまで待機するコルーチンヘルパー
    // Time.timeScale=0 でも動作するように、Realtime系のWaitForSecondsを使うか、
    // Input.GetKeyDown のみに依存するようにする
    IEnumerator WaitForKeyPress(KeyCode key)
    {
        // Time.timeScale=0 の場合でもInput.GetKeyDownは動作する
        // yield return new WaitForEndOfFrame(); は Time.timeScale=0 でも動作する
        while (!Input.GetKeyDown(key))
        {
            yield return null; // yield return null はTime.timeScaleに影響されない
        }
    }

    //終了して時間を戻すコルーチン
    void EndConversation()
    {
        talkPanel.SetActive(false);
        GameManager.gameState = GameState.playing;
        isTalking = false;
        canPressE = false;
        
        Time.timeScale = 1f;　//ゲーム時間を再開
    }

    //範囲にPlayerが近づいた時にフラグが立つ
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            isPlayerInRange = true;
        }
    }

    //範囲からPlayerが離れた時にフラグがなくなる
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            isPlayerInRange = false;

            //念のためコルーチンを止め時間を戻す
            //if (isTalking)
            //{
            //    StopAllCoroutines();
            //    EndConversation(); // 時間も元に戻す
            //}
        }
    }

}
