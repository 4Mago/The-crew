using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] int nextLevelIndex = -1;

    PlayerHealth playerHealth;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void OnEnable()
    {
        GameEvents.OnLevelWin += HandleWin;
    }

    void OnDisable()
    {
        GameEvents.OnLevelWin -= HandleWin;
    }

    void Start()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
            playerHealth = player.GetComponent<PlayerHealth>();
    }

    public void RespawnPlayer()
    {
        if (playerHealth != null)
            playerHealth.Respawn();
    }

    void HandleWin()
    {
        Debug.Log("[GameManager] LEVEL WIN!");
        StartCoroutine(WinRoutine());
    }

    IEnumerator WinRoutine()
    {
        // Confetti placeholder: spawn some cubes
        for (int i = 0; i < 15; i++)
        {
            GameObject confetti = GameObject.CreatePrimitive(PrimitiveType.Cube);
            confetti.transform.localScale = Vector3.one * 0.2f;
            confetti.transform.position = Camera.main.transform.position + Camera.main.transform.forward * 3f
                + new Vector3(Random.Range(-2f, 2f), Random.Range(0f, 3f), Random.Range(-2f, 2f));

            Rigidbody rb = confetti.AddComponent<Rigidbody>();
            rb.AddForce(Vector3.up * Random.Range(3f, 8f) + Random.insideUnitSphere * 3f, ForceMode.Impulse);

            Renderer rend = confetti.GetComponent<Renderer>();
            if (rend != null)
                rend.material.color = new Color(Random.value, Random.value, Random.value);

            Destroy(confetti, 3f);
        }

        yield return new WaitForSeconds(3f);

        if (nextLevelIndex >= 0)
            SceneManager.LoadScene(nextLevelIndex);
        else
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}