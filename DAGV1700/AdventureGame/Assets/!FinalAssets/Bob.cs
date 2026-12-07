using System;
using UnityEngine;
using UnityEngine.UIElements;



public class Bob : MonoBehaviour
{
    float yVal;
    
    [SerializeField]
    public float bobAmount;
    [SerializeField]
    public float height;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
        yVal = Mathf.Sin(Time.time * bobAmount) * height;
        transform.position = new Vector2(transform.position.x,-3.74f + yVal);
    }
}
