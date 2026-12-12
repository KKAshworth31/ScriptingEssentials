using UnityEngine;

public class CoinComplete : MonoBehaviour
{
        public int totalCoins = 0;
        [SerializeField]
        public IntData coinValue;

    // Update is called once per frame
    
    void Update()
    {
        totalCoins = coinValue.value;
        if (totalCoins == 1)
        {
            gameObject.SetActive(true);
        }
        else
        {
            gameObject.SetActive(false);
        }
    }
}
