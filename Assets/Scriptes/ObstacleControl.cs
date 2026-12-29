using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObstacleControl : MonoBehaviour
{
    PlayerAnimationControl playerAnimationControl;
    // Start is called before the first frame update
    public GameObject effectObject;
    public float Power;
    void effect()
    {
        Rigidbody2D rb = GetComponent<Rigidbody2D>();

        for (int i = 0; i < 20; i++)
        {
            Vector2 randomDirection = Random.insideUnitCircle.normalized; // 2D에서 원형 랜덤 방향 벡터 반환
            Vector3 pos = transform.position;
            Quaternion rotation = Quaternion.LookRotation(Vector3.forward, randomDirection); // Z 축을 기준으로 랜덤 방향으로 회전

            GameObject newObject = Instantiate(effectObject, pos, rotation);
            Rigidbody2D rigidbody = newObject.GetComponent<Rigidbody2D>();
            rigidbody.AddForce(randomDirection * Power);

            Destroy(newObject, 3);
        }
    }

    private void Start()
    {
        Power = 100.0f;
    }
    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("HitBox"))
        {
            playerAnimationControl = collision.transform.parent.GetComponent<PlayerAnimationControl>();
            if (!playerAnimationControl.damage)
            {
                playerAnimationControl.damage = true;
                playerAnimationControl.animator.SetTrigger("Damage");
            }
       
            effect();
            Destroy(gameObject);
        }

    }
}
