using System.Collections;
using TMPro;
using UnityEngine;

public class TalkController : MonoBehaviour
{
    public MessageData message;

    //ボタン判定
    bool isPlayerInRange; // プレイヤーがドアの範囲内にいるか
    bool isTalking;       // 会話中かどうか
    bool canPressE;       // Eキーを押せる状態かどうか

    //対象UI
    GameObject canvas;
    GameObject talkPanel;
    TextMeshProUGUI nameText;
    TextMeshProUGUI messageText;

    private void Start()
    {
        canvas = GameObject.FindGameObjectWithTag("Canvas");
        talkPanel = canvas.transform.Find("TalkPanel").gameObject;
        nameText = talkPanel.transform.Find("NameText").GetComponent<TextMeshProUGUI>();
        messageText = talkPanel.transform.Find("MessageText").GetComponent<TextMeshProUGUI>();
    }

    private void Update()
    {
        // messageがnullの場合は処理しない
        if (message == null || message.msgArray == null || message.msgArray.Length == 0)
        {
            // Debug.LogWarning("メッセージデータが設定されていないか、メッセージがありません。");
            return;
        }

        if (isPlayerInRange && !isTalking && Input.GetKeyDown(KeyCode.E))
        {
            StartConversation();
        }
    }

    //最初に調べると発動するメソッド
    void StartConversation()
    {
        // メッセージデータが有効かチェック
        if (message == null || message.msgArray == null || message.msgArray.Length == 0)
        {
            Debug.LogWarning("会話を開始できません。メッセージデータが設定されていないか、メッセージがありません。");
            return;
        }

        isTalking = true;　//トーク中
        GameManager.gameState = GameState.talk; //ゲームステータスもtalkに　

        talkPanel.SetActive(true); //トークパネルを表示

        Time.timeScale = 0f; // トーク中はゲーム時間を停止

        StartCoroutine(TalkProcess()); //ゲーム停止中に次のトークに進むためのコルーチン
    }

    //ゲーム停止中に次のトークに進むためのコルーチン
    IEnumerator TalkProcess()
    {
        for (int i = 0; i < message.msgArray.Length; i++)
        {
            nameText.text = message.msgArray[i].name; //メッセージの名前を表示
            messageText.text = message.msgArray[i].message; //メッセージの本文を表示

            // 入力フラッシュ防止
            canPressE = false;
            yield return new WaitForSecondsRealtime(0.1f);
            canPressE = true;

            // どのメッセージでもEキー入力を待つ（最後のメッセージの後も待つように変更）
            yield return WaitForKeyPress(KeyCode.E);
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
        }
    }
}
