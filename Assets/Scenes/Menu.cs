using UnityEngine;

public class Menu : MonoBehaviour
{
    public Level Prefab;
    public Transform Parent;
    public int LevelCount;
    public int LockNumber;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        for (int a = 0; a < LevelCount; a++)
        {
            Level level = Instantiate(Prefab, Parent);
            bool IsLock = false;
            int random = Random.Range(0, 4);

            if (LockNumber <= a+1) 
            {
                IsLock = true;
            }
            level.Init(a+1, IsLock, random);

        }

    }
}
