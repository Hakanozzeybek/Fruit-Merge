using UnityEngine;

public class InitilizeSound : MonoBehaviour
{

    public static InitilizeSound instance;
    void Awake()
    {
        if(instance !=null)
        {
           Destroy(gameObject);
        }
        else
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }
}
