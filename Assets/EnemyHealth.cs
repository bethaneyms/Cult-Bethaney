using UnityEngine;
using UnityEngine.UI

public class EnemyHealth : MonoBehaviour

{

    public Slider healthBar;
    public TextMeshProGUI scoreText;
    public GameObject cultists;
    public Transform spawnPoint;
    public AudioSource hitSound;

    private float currentHealth = 100f;
    int score = 0;

    void update()
    {
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
            TakeDamage(10f);
        SpawnCultists();
        if (hitSound != null)
            hitSound.Play();
    }
}
