using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class CancyDestroy : MonoBehaviour
{
    public CandyManager candyManager;
    public int reward;

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Candy")
        {
            //指定数だけCandyのストックを増やす
            candyManager.AddCandy(reward);
            
            Destroy(other.gameObject);
        }
    }
}
