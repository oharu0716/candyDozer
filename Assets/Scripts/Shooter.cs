using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using TMPro;

public class Shooter : MonoBehaviour
{
    const int MaxShotPower = 5;
    const int RecoverySeconds = 3;

    int shotPower = MaxShotPower;
    AudioSource shotSound;

    public GameObject[] candyPrefabs;
    public Transform candyParentTransform;
    public CandyManager candyManager;
    public float shotForce;
    public float shotTorque;
    public float baseWidth;
    public TextMeshProUGUI shotPowerText;
    //巨大キャンディまでのカウントと巨大キャンディプレハブ
    int bic_counter;
    public GameObject[] bicCandyPrefabs;
    

    void Start()
    {
        shotSound = GetComponent<AudioSource>();
    }

    public void Shot()
    {
        //キャンディのストックがないならばShotしない
        if (candyManager.GetCandyAmount() <= 0) return;
        if (shotPower <= 0) return;

        //プレハブからCandyオブジェクトを生成
        GameObject candy = (GameObject)Instantiate(
            SampleCandy(),
            GetInstantiatePosition(),
            Quaternion.identity
        );

        //candy.transform.parent = candyParentTransform;
        candy.transform.SetParent(candyParentTransform, false);

        Rigidbody candyRigitBody = candy.GetComponent<Rigidbody>();
        candyRigitBody.AddForce(transform.forward * shotForce);
        candyRigitBody.AddTorque(new Vector3(0, shotTorque, 0));

        //Candyのストックを消費
        candyManager.ConsumeCandy();
        //巨大キャンディまでのカウントダウン
        bic_counter++;
        //ShotPowerを消費
        ConsumePower();
        //サウンドを再生
        shotSound.Play();

    }

    void ConsumePower()
    {
        //shotpowerを消費すると同時に回復のカウントをスタート
        shotPower--;
        StartCoroutine(RecoverPower());
    }

    IEnumerator RecoverPower()
    {
        //一定秒数まった後にshotpowerを回復
        yield return new WaitForSeconds(RecoverySeconds);
        shotPower++;
    }

    GameObject SampleCandy()
    {
        int index = Random.Range(0, candyPrefabs.Length);
        if (bic_counter == 10)
        {
            bic_counter = 0;
            return bicCandyPrefabs[index];
        }
        return candyPrefabs[index];
    }

    Vector3 GetInstantiatePosition()
    {
        float x = baseWidth * (Input.mousePosition.x / Screen.width) - (baseWidth / 2);
        return transform.position + new Vector3(x, 0, 0);
    }

    // Update is called once per frame
    void Update()
    {
        //ShotPowerの残数を＋の数で表示
        string label = "";
        for (int i = 0; i < shotPower; i++) label += "♥";

        shotPowerText.text = label;

        if (Input.GetButtonDown("Fire1")) Shot();
    }
}
