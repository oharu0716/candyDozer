using System.Collections;
using System.Reflection.Emit;
using TMPro;
using UnityEngine;

public class CandyManager : MonoBehaviour
{
    const int DefaultCandyamount = 30;
    const int RecoverySeconds = 10;
    //現在のキャンディのストック数
    public int candy = DefaultCandyamount;
    //ストック回復までの残り秒数
    int counter;
    public TextMeshProUGUI candyAmount;
    

    public void ConsumeCandy()
    {
        if (candy > 0) candy--;
    }

    public int GetCandyAmount()
    {
        return candy;
    }

    public void AddCandy(int amount)
    {
        candy += amount;
    }

    void Update()
    {
        //キャンディのストック数を表示
        string label = "Candy : " + candy;

        //回復カウントしている時明け秒数を表示
        if (counter > 0) label = label + "(" + counter + "s)";
        candyAmount.text = label;

        if (candy < DefaultCandyamount && counter <= 0)
        {
            StartCoroutine(RecoverCandy());
        }
    }

    IEnumerator RecoverCandy()
    {
        counter = RecoverySeconds;

        while (counter > 0)
        {
            yield return new WaitForSeconds(1.0f);
            counter--;
        }

        candy++;
    }
}
