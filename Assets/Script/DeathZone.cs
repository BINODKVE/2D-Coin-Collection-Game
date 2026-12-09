using UnityEngine;
using UnityEngine.SceneManagement;

public class DeathZone : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("DeathZone touched: " + other.gameObject.name);

        if (other.CompareTag("Player"))
        {
            Debug.Log("PLAYER DEATH!");
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}