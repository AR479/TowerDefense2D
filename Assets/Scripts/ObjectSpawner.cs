using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectSpawner : MonoBehaviour
{
    [SerializeField] int waveNumber;
    [SerializeField] private List<Wave> waves;

    [System.Serializable]
    class Wave
    {
        public ObjectPool pool;
        public float timer;
        public float interval;
        public int maxCount;
        public int currentCount;
    }
    
    // Start is called before the first frame update
    void Start()
    {
        waves[waveNumber].timer = waves[waveNumber].interval;
    }

    // Update is called once per frame
    void Update()
    {
        waves[waveNumber].timer -= Time.deltaTime;

        if (waves[waveNumber].timer <= 0)
        {
            waves[waveNumber].timer = waves[waveNumber].interval;
            GameObject obj = waves[waveNumber].pool.GetObject();
            obj.transform.position = transform.position;
            obj.SetActive(true);
            waves[waveNumber].currentCount++;
        }

        if(waves[waveNumber].currentCount>= waves[waveNumber].maxCount)
        {
            waves[waveNumber].currentCount = 0;
            waveNumber++;
            if (waveNumber == waves.Count)
            {
                waveNumber = 0;
            }
            waves[waveNumber].timer = waves[waveNumber].interval;
        }
    }
}
