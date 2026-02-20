using UnityEngine;

public class Trap_FakeWall : MonoBehaviour
{
    private bool used;

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (!used && collision.gameObject.CompareTag("Player"))
        {
            used = true;
            GetComponent<Collider2D>().enabled = false;
        }
    }
}