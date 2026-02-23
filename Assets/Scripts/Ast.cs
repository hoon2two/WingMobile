using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ast : MonoBehaviour
{

    Transform tr;

    int speed;
    public int hp; // 운석 체력

    private void Awake()
    {
        tr = transform; //자기 자신 참조 캐싱
    }

    // Start is called before the first frame update
    void Start()
    {
        speed = Random.Range(10, 20);
        hp = Random.Range(1, 10);
        tr.localScale = new Vector3(Random.Range(3, 6), Random.Range(3,6), Random.Range(3, 7)); //크기
        tr.position = new Vector3(Random.Range(-28, 28), 0, Random.Range(30, 70));  //생성 위치
    }

    // Update is called once per frame
    void Update()
    {
        tr.Translate(Vector3.back * speed * Time.deltaTime);

        Destroy(tr.gameObject, 8.0f);
    }

    public void Hit()
    {
        //Debug.Log("운석쪽 출력!!");
        if (hp > 0)
        {
            hp--;
            //Debug.Log("운석체력: " + hp);

            Transform obj = Instantiate(GameManager.instance.expHit, tr.position, Quaternion.identity);
            Destroy(obj.gameObject, 1.0f);

            GameManager.instance.scoreText.text = "점수: " + (GameManager.instance.score += 10);
        }

        else
        {
            Transform obj = Instantiate(GameManager.instance.expDestroy, tr.position, Quaternion.identity);
            Destroy(tr.gameObject);

            Destroy(obj.gameObject, 1.0f);
            GameManager.instance.scoreText.text = "점수: " + (GameManager.instance.score += 100);
        }
    }
}
