using UnityEngine;

public class GameManager : MonoBehaviour
{
    public int zombieKillCnt, threshold;
    public GameObject levelBlockObj;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        zombieKillCnt = 0;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void updateKillCnt()
    {
        zombieKillCnt ++;
        if (zombieKillCnt >= threshold)
        {
            Destroy(levelBlockObj);
        }
    }
}
