using UnityEngine;

public class Normal : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
     private void OnTriggerEnter(Collider other)
    {
    
        if (other.CompareTag("Player"))
        {
            MySimpleCharacterController player = other.GetComponent<MySimpleCharacterController>();
       
            if (player != null)
            {
                player.maxJumps = 1;
                player.fixGRav = true;
                player.gravity = -9.81f;
            }
       
        }

        
   }

}
