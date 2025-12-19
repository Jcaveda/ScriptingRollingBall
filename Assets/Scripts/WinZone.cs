using UnityEngine;

public class WInZone : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("WinScene");
        
    }
}
