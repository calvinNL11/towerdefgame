using System.Collections.Generic;
using UnityEngine;

public class EntitySummoner : MonoBehaviour
{
    public static List<Enemy> EnemiesInGame;
    public static List<Transform> EnemiesInGameTransform;
    public static Dictionary<int, GameObject> EnemyPrefabs;
    public static Dictionary<int, Queue<Enemy>> EnemyObjectPools;
    private static bool IsInitialized;

    public static void init()
    {
        if (IsInitialized) return;

        EnemyPrefabs = new Dictionary<int, GameObject>();
        EnemyObjectPools = new Dictionary<int, Queue<Enemy>>();
        EnemiesInGame = new List<Enemy>();
        EnemiesInGameTransform = new List<Transform>();

        Enemysummondata[] Enemies = Resources.LoadAll<Enemysummondata>("Enemies");
        foreach (Enemysummondata enemy in Enemies)
        {
            EnemyPrefabs.Add(enemy.EnemyID, enemy.EnemyPrefab);
            EnemyObjectPools.Add(enemy.EnemyID, new Queue<Enemy>());
        }

        IsInitialized = true;
    }

    public static Enemy SummonEnemy(int EnemyID)
    {
        if (!EnemyPrefabs.ContainsKey(EnemyID))
        {
            Debug.LogError($"Enemy ID {EnemyID} not found!");
            return null;
        }

        Enemy SummonedEnemy = null;
        Queue<Enemy> pool = EnemyObjectPools[EnemyID];

        if (pool.Count > 0)
        {
            SummonedEnemy = pool.Dequeue();
            SummonedEnemy.gameObject.SetActive(true);
            SummonedEnemy.Init();
        }
        else
        {
            GameObject newEnemy = Object.Instantiate(EnemyPrefabs[EnemyID], GameLoopManager.NodePositions[0], Quaternion.identity);
            SummonedEnemy = newEnemy.GetComponent<Enemy>();
            SummonedEnemy.Init();
        }

        EnemiesInGame.Add(SummonedEnemy);
        EnemiesInGameTransform.Add(SummonedEnemy.transform);
        SummonedEnemy.ID = EnemyID;

        return SummonedEnemy;
    }

    public static void RemoveEnemy(Enemy enemy)
    {
        if (enemy == null) return;

        if (EnemyObjectPools.ContainsKey(enemy.ID))
            EnemyObjectPools[enemy.ID].Enqueue(enemy);

        enemy.gameObject.SetActive(false);
        EnemiesInGameTransform.Remove(enemy.transform);
        EnemiesInGame.Remove(enemy);
    }
}









