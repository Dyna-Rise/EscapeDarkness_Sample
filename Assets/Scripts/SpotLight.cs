using UnityEngine;

public class SpotLight : MonoBehaviour
{
    // プレイヤーへの参照をInspectorから設定できるようにする
    public PlayerController player;

    // スポットライトの回転速度（スムーズな動きのため）
    public float rotationSpeed = 20f;

    private void Start()
    {
        //最初は下向き
        transform.rotation = Quaternion.Euler(0, 0, 180);
    }

    void LateUpdate()
    {
        // プレイヤーが設定されているか確認
        if (player == null)
        {
            Debug.LogWarning("SpotLight: PlayerControllerが設定されていません。");
            return;
        }

        // プレイヤーの角度（angleZ）を取得
        float targetAngle = player.angleZ;

        // 現在の回転角度を取得
        float currentAngle = transform.eulerAngles.z;

        // ターゲット角度と現在の角度の間をスムーズに補間
        // Z軸周りの回転なので、Vector3.forward を使う
        Quaternion targetRotation = Quaternion.Euler(0, 0, (targetAngle - 90));
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
    }

}
