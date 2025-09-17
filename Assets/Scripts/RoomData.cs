using UnityEngine;
using UnityEngine.SceneManagement;

public enum DoorDirection
{
    up,
    down
}

public class RoomData : MonoBehaviour
{
    public string roomName;
    public string nextRoomName;
    public string nextScene;
    public bool openedDoor;
    public DoorDirection direction;

    public MessageData message;

    public GameObject door;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            ChangeScene();
        }
    }

    public void ChangeScene()
    {
        RoomManager.toRoomNumber = nextRoomName;
        Debug.Log("シーン名" + RoomManager.toRoomNumber);
        SceneManager.LoadScene(nextScene);
    }

    public void DoorOpenCheck()
    {
        if (openedDoor)
        {
            door.SetActive(false);
        }
    }

}