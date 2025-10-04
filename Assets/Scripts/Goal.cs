using UnityEngine;

public class Goal : MonoBehaviour
{
    [Header("UI Text to show on win")]
    [SerializeField] private GameObject winText;

    private void Start()
    {
        if (winText != null)
            winText.SetActive(false); // hide at start
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Check if player collided
        if (other.CompareTag("Player"))
        {
            if (winText != null)
                winText.SetActive(true);

            gameObject.SetActive(false);
        }
    }
}
