void OnTriggerEnter2D(Collider2D other)
{
    if (other.CompareTag("Player"))
    {
        LevelUnlocker.Instance.UnlockNextLevel();
        GameManager.Instance.LoadNextLevel();
    }
}