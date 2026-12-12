using UnityEngine;

public class CoinCollection : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public IntData totalCoins;
    public int coinValue = 1;
    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        {
           totalCoins.value += coinValue;
           gameObject.SetActive(false);
        }
    }
}
