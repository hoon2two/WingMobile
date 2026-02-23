using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{

    [SerializeField] Transform ast;  //운석 프리팹

    public Transform wing;  //전투기 참조 오브젝트

    bool isSpawn = false; //코루틴 제어 플래그

    public int score = 0;
    public int hp = 3;

    public Button restartBtn;

    //파티클
    public Transform expHit;
    public Transform expDestroy;

    //public TextMeshPro hpText;  
    public TextMeshProUGUI hpText;
    public TextMeshProUGUI scoreText;

    //public Text hpText;

    bool isRight = false;
    bool isLeft = false;    
    public bool isFire = false;

    public GameObject quitUI;

    public static GameManager instance;

    private void Awake()
    {
        instance = this;
    }

    // Start is called before the first frame update
    void Start()
    {
        hpText.text = "체력: " + hp;
        scoreText.text = "점수: " + score;

        restartBtn.gameObject.SetActive(false);
        quitUI.gameObject.SetActive(false); 
    }

    // Update is called once per frame
    void Update()
    {
        //MakeAst();
        StartCoroutine(MakeAsteroid());

        MoveStart();
    }

    IEnumerator MakeAsteroid()
    {
        if (!isSpawn)
        {
            isSpawn = true;

            Debug.Log("출력");
            Instantiate(ast);
            yield return new WaitForSeconds(Random.Range(0, 2));

            isSpawn = false;
        }
    }

    // 
    void MakeAst()
    {
        if(Random.Range(0, 1000) > 995 )
        {
            Debug.Log("출력");
            Instantiate(ast);
        }
    }

    public void Restart()
    {
        SceneManager.LoadScene("Main");
    }

    void MoveStart()
    {
        Vector3 pos = Camera.main.WorldToScreenPoint(wing.transform.position);

        if (isLeft && pos.x > Screen.width * 0.08)   //왼쪽
        {
            Vector3 dir = Vector3.zero;
            dir.x = -20;

            wing.transform.Translate(dir * Time.deltaTime);
        }

        if (isRight && pos.x < Screen.width - Screen.width * 0.08)   //오른쪽
        {
            Vector3 dir = Vector3.zero;
            dir.x = 20;

            wing.transform.Translate(dir * Time.deltaTime);
        }
    }

    //----------------------------
    public void RightButton()
    {
        isRight = true;
    }

    public void LeftButton()
    {
        isLeft = true;
    }

    public void MoveStop()
    {
        isRight = false;
        isLeft = false;
    }

    // 발사 버튼
    public void FireStart()
    {
        isFire = true;
    }

    public void FireStop()
    {
        isFire = false;
    }

    //게임 종료 버튼

    public void Quit()
    {
        Application.Quit(); // 실 프로그램 종료, 유니티 에딧에서는 테스트 불가능
    }
    
    public void QuitCancel()
    {
        quitUI.SetActive(false);
    }

    public void QuitStart()
    {
        quitUI.SetActive(true);
    }
}
