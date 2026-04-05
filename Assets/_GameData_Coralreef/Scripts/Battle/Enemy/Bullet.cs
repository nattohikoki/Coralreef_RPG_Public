using UnityEngine;
using Nattohikoki_Utility;

public class Bullet : MonoBehaviour
{
    [SerializeField]
    private int _damageScore;
    private Rigidbody2D _rb;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
    }

 // private void OnTriggerEnter2D(Collider other)
 // {
 //     
 // }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            EditorOnlyDebug.Log("player is damaged");
        }
    }
}
