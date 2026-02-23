using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Wing : MonoBehaviour
{
    int speed = 40;

    [SerializeField] Transform missile; //미사일 프리팹

    public Transform rPos;  //프리팹 생성위치
    public Transform lPos;

    bool isFire = true; //코루틴 제어 플래그

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //MoveWing();
        //ShootMissile();
        ShootMissileM();
    }

    void MoveWing()
    {
        float move = speed * Time.deltaTime;
        float keyF = Input.GetAxis("Vertical");
        float keyS = Input.GetAxis("Horizontal");

        //transform.Translate(Vector3.forward * move * keyF);
        //transform.Translate(Vector3.right * move * keyS);

        //Debug.Log("스크린 가로 :" + Screen.width + "스크린 세로 :" + Screen.height);
        Vector3 pos = Camera.main.WorldToScreenPoint(transform.position);

        //Debug.Log("전투기 위치 :" +pos);

        //왼쪽
        if ((keyS < 0 && pos.x > 0) || (keyS > 0 && pos.x < Screen.width))
        {
            //print("0보다 낮다");

            transform.Translate(Vector3.right * move * keyS);
        }

        // 오른쪽
        //if (keyS > 0 && pos.x < Screen.width)
        //{
        //    transform.Translate(Vector3.right * move * keyS);
        //}

        //뒤쪽
        if ((keyF < 0 && pos.y > 0) || (keyF > 0 && pos.y < Screen.height))
        {
            transform.Translate(Vector3.forward * move * keyF);
        }

        //앞쪽
        //if (keyF > 0 && pos.y < Screen.height)
        //{
        //    transform.Translate(Vector3.forward * move * keyF);
        //}

    }

    // PC
    void ShootMissile()
    {
        if( Input.GetButton("Fire1") && isFire)
        {
            //Debug.Log("발사");
            StartCoroutine(MakeMissile());
        }
    }

    //모바일
    void ShootMissileM()
    {
        if(GameManager.instance.isFire && isFire)
        {
            StartCoroutine(MakeMissile());
        }
    }

    IEnumerator MakeMissile()
    {
        isFire = false;

        Transform tr_1 = Instantiate(missile, rPos.position, rPos.rotation);
        Transform tr_2 = Instantiate(missile, lPos.position, lPos.rotation);

        tr_1.GetComponent<Rigidbody>().velocity = Vector3.forward * 80;
        tr_2.GetComponent<Rigidbody>().velocity = Vector3.forward * 80;

        yield return new WaitForSeconds(0.1f);

        isFire = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "AST")
        {
            GameManager.instance.hp--;

            other.GetComponent<Ast>().hp = 0;
            other.GetComponent<Ast>().Hit();

            if(GameManager.instance.hp <= 0)
            {
                GameManager.instance.hp = 0;    //음수 표기 방지용
                this.gameObject.SetActive(false);

                //재시작 버튼
                GameManager.instance.restartBtn.gameObject.SetActive(true);
            }

            GameManager.instance.hpText.text = "체력: " + GameManager.instance.hp;
        }
    }

    public void Restart()
    {
        SceneManager.LoadScene("Main");
    }
}
