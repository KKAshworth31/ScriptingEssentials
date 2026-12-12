using UnityEngine;

public class Water : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
    
        if (other.CompareTag("Player"))
        {
            MySimpleCharacterController player = other.GetComponent<MySimpleCharacterController>();
       
            if (player != null)
            {
                player.maxJumps = 50;
                player.gravity = -6;
            }
       
        }

        
   }

}
