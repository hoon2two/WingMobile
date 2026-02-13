using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Missile : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (transform.position.z > 35) Destroy(this.gameObject);
        else Destroy(this.gameObject, 3.0f);

    }

    //충돌 처리
    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "AST")
        {
            other.SendMessage("Hit", SendMessageOptions.DontRequireReceiver);

            //other.GetComponent<Ast>().Hit();

            Destroy(this.gameObject);
        }
    }
}
