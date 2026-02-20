using UnityEngine;

public class Trap_MovingGoal : MonoBehaviour
{
    public Transform fakePosition;
    public Transform realPosition;
    private bool moved;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!moved && other.CompareTag("Player"))
        {
            transform.position = fakePosition.position;
            moved = true;
            Invoke(nameof(MoveToReal), 1f);
        }
    }

    void MoveToReal()
    {
        transform.position = realPosition.position;
    }
}