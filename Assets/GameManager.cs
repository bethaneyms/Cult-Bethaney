using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
public interface score;
public TextMeshProUGUI scoreText;
public GameObject clickPrefab;
{
    public void onClick()
    {
        score++;
        scoreText.Text = ("Score: " + score);
        spawnObject();

        void spawnObject()
        {
            Vector3 mousePos = Camera.Main.ScreenToWorldPoint(Input.mousePos);
            mousePos.z = 0;
            Instantiate(clickPrefab, mousePos, Quanterion.Identity)
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
