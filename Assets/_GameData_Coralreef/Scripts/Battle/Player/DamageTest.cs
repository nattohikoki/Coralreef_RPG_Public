using UnityEngine;

public class DamageTest : MonoBehaviour
{
    [SerializeField]
    private CharacterStatus status;
    [SerializeField]
    private int damage = 5;
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Bullet")
        {
            status.TakeDamage(damage);
        }
    }
}
