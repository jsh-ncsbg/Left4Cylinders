using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaveManager : MonoBehaviour
{
    [SerializeField]
    private ZmbSpawner spawner;
    [SerializeField]
    private GameObject normalZombie;
    [SerializeField]
    private GameObject runnerZombie;

    [SerializeField]
    private int initialCount = 5;
    [SerializeField]
    private int countIncrease = 3;
    [SerializeField]
    private float spawnInterval = 0.5f;
    [SerializeField]
    private float waveInterval = 5f;

    private readonly List<GameObject> aliveZombies = new();

    public int CurrentWave { get; private set; }

    private void Start()
    {
        StartCoroutine(RunWaves());
    }

    public int AliveCount
    {
        get
        {
            int count = 0;

            foreach (GameObject zombie in aliveZombies)
            {
                if (zombie != null)
                    count++;
            }

            return count;
        }

    }

    private IEnumerator RunWaves()
    {
        while (true)
        {
            CurrentWave++;

            int count = initialCount +
                (CurrentWave - 1) * countIncrease;

            float runnerChance = Mathf.Min(
                (CurrentWave - 1) * 0.1f, 0.4f
            );

            Debug.Log($"Wave {CurrentWave} started");

            for (int i = 0; i < count; i++)
            {
                GameObject prefab = Random.value < runnerChance
                    ? runnerZombie
                    : normalZombie;

                GameObject zombie = spawner.Spawn(prefab);

                if (zombie != null)
                    aliveZombies.Add(zombie);

                yield return new WaitForSeconds(spawnInterval);
            }

            yield return new WaitUntil(() =>
            {
                aliveZombies.RemoveAll(zombie => zombie == null);
                return aliveZombies.Count == 0;
            });

            yield return new WaitForSeconds(waveInterval);
        }
    }
}