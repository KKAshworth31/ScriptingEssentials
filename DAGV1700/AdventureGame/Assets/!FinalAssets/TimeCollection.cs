using System.Threading;
using UnityEngine;

public class TimeCollection : MonoBehaviour
{
   public float starTime = 0f;
   

    void Start()
    {
        
    }
    void Update()
    {

        
            if (starTime < 120)
            {
                starTime += Time.deltaTime;
                

            } else
            {
                gameObject.SetActive(false);
            }
        
    }
}
