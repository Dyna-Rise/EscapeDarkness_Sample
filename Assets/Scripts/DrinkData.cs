using UnityEngine;

public class DrinkData : MonoBehaviour
{
    Rigidbody2D rbody;
    public int itemNum;

    private void Start()
    {
        rbody = GetComponent<Rigidbody2D>();
        rbody.bodyType = RigidbodyType2D.Static;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if(GameManager.playerHP < 3)
            {
                GameManager.playerHP++;
            }

            GameManager.itemsPickedState[itemNum] = true;

            CircleCollider2D col = GetComponent<CircleCollider2D>();
            col.enabled = false;

            rbody.bodyType = RigidbodyType2D.Dynamic;
            rbody.AddForce(Vector2.up * 5.0f, ForceMode2D.Impulse);

            Destroy(gameObject, 0.5f);
        }
    }
}
