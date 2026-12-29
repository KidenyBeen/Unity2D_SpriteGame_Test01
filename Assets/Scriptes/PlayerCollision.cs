using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCollision : MonoBehaviour
{
    
    PlayerAnimationControl playerAnimationControl;
    public GameObject effectObject;
    public float Power;
    void effect(GameObject collision)
    {
        Rigidbody2D rb = GetComponent<Rigidbody2D>();

        for (int i = 0; i < 20; i++)
        {
            Vector2 randomDirection = Random.insideUnitCircle.normalized; // 2D에서 원형 랜덤 방향 벡터 반환
            Vector3 pos = collision.transform.position;
            Quaternion rotation = Quaternion.LookRotation(Vector3.forward, randomDirection); // Z 축을 기준으로 랜덤 방향으로 회전

            GameObject newObject = Instantiate(effectObject, pos, rotation);
            Rigidbody2D rigidbody = newObject.GetComponent<Rigidbody2D>();
            rigidbody.AddForce(randomDirection * Power);

            Destroy(newObject, 3);
        }
    }
    // Start is called before the first frame update
    void Start()
    {
        Power = 100.0f;
        playerAnimationControl = transform.parent.GetComponent<PlayerAnimationControl>();
    }

    // Update is called once per frame
    
    private void OnTriggerStay2D(Collider2D collision)
    {
        print("지금 어택 박스랑 충돌중이야");
        if (collision.CompareTag("Enemy") && playerAnimationControl.breakEnemy) //적 파괴가 true 일때 태그가 
        {
            print("부딪쳤어");
            playerAnimationControl.pointNext += 50;
            effect(collision.gameObject);
            Destroy(collision.gameObject);
            playerAnimationControl.breakEnemy = false;
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        print("나갔어");
    }
    
}
