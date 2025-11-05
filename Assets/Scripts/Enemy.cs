using UnityEngine;

using UnityEngine;

public class Enemy : MonoBehaviour
{
    public int NodeIndex;
    public float Maxhealth = 10;
    public float health;
    public float speed = 2;
    public int ID;

    public void Init()
    {
        health = Maxhealth;

        // Start net iets vóór de eerste node zodat MoveTowards echt beweegt
        transform.position = GameLoopManager.NodePositions[0] - (GameLoopManager.NodePositions[1] - GameLoopManager.NodePositions[0]).normalized * 0.1f;

        NodeIndex = 0;
    }
}
