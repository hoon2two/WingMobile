using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{

    [SerializeField] Transform ast;  //운석 프리팹

    bool isSpawn = false; //코루틴 제어 플래그

    //파티클
    public Transform expHit;
    public Transform expDestroy;


    public static GameManager instance;

    private void Awake()
    {
        instance = this;
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //MakeAst();
        StartCoroutine(MakeAsteroid());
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
}
