using UnityEngine;

public class GameStart : MonoBehaviour
{
    public GameObject startMenu;

    void Start()
    {
        // Game सुरु हुँदा Start Menu देखाउने
        startMenu.SetActive(true);

        // Game रोक्ने
        Time.timeScale = 0f;
    }

    public void StartGame()
    {
        // Start Menu हटाउने
        startMenu.SetActive(false);

        // Game सुरु गर्ने
        Time.timeScale = 1f;
    }
}