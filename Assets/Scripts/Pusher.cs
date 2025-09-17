using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pusher : MonoBehaviour
{
    Vector3 startPosition;
    public float amplitude;
    public float speed;
    public CancyDestroy candyDestroy;
    public bool fever;

    void Start()
    {
        startPosition = transform.localPosition;
    }

    // Update is called once per frame
    void Update()
    {
        float z;
        if (candyDestroy.fever_count == 10)
        {
            z = amplitude * Mathf.Sin(Time.time * (speed + 1));
            fever = true;
            //candyDestroy.fever_count = 0;
        }
        else
        {
            z = amplitude * Mathf.Sin(Time.time * speed);
        }
        //Time.timeはゲームが始まってからの経過時間

        transform.localPosition = startPosition + new Vector3(0, 0, z);
    }
    
    IEnumerator RecoverCandy()
    {
        yield return null;
    }
}
