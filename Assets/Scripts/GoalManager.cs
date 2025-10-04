using UnityEngine;

public class GoalManager : MonoBehaviour
{
    [Header("Goal Settings")]
    [SerializeField] private GameObject goal; // assign your Goal
    [SerializeField] private GoalArrow2D goalArrow; // assign your Goal prefab
    [SerializeField] private float minDistanceFromCenter = 50f; // radius from (0,0) to avoid
    [SerializeField] private float xMin = -300f;
    [SerializeField] private float xMax = 300f;
    [SerializeField] private float yMin = -200f;
    [SerializeField] private float yMax = 200f;

    public Transform SpawnedGoal { get; private set; }

    void Start()
    {
        Vector2 spawnPos = GenerateRandomPosition();
        goal.transform.position = spawnPos;
        goal.SetActive(true);

        goalArrow.goal = goal.transform;
    }

    private Vector2 GenerateRandomPosition()
    {
        Vector2 pos;
        int maxTries = 100; // avoid infinite loops
        int tries = 0;

        do
        {
            float x = Random.Range(xMin, xMax);
            float y = Random.Range(yMin, yMax);
            pos = new Vector2(x, y);
            tries++;
        } while (pos.magnitude < minDistanceFromCenter && tries < maxTries);

        return pos;
    }
}
