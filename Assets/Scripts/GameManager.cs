using UnityEngine;

public enum GameState
{
    playing,
    talk,
    gameover,
    gameclear,
    stop,
    ending
}

public class GameManager : MonoBehaviour
{
    public static GameState gameState;

    public static bool[] doorsOenedState = { false, false, false };  //ドアの開閉状況

    public static int key1 = 0; //鍵1の持ち数
    public static int key2 = 0; //鍵2の持ち数
    public static int key3 = 0; //鍵3の持ち数
    public static bool[] keysPickedState = { false, false, false }; //鍵の取得状況

    public static int bill = 0; //お札の持ち数
    public static bool[] itemsPickedState = { false, false, false, false, false }; //アイテムの取得況

    public static bool hasSpotLight; //スポットライトを持っているか

    public static int playerHP = 3;


    void Awake()
    {
        //まずはゲームを開始状態にする
        gameState = GameState.playing;
    }
}
