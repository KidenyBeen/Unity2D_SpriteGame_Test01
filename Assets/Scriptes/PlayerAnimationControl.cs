using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SocialPlatforms;

public class PlayerAnimationControl : MonoBehaviour
{
    public Animator animator;
    public float workBlendfloat;    //블렌드 0~1 값을 읽어오는 부분.
    public float elapsedTime;
    public bool damage;
    public int hp;
    public int pointNext;   //다음 래벨로 올라가기 위해서 Point를 누적해야 한다.
    public int Stage;
    public bool breakEnemy;    //적 파괴 판정을 읽어줄 친구.

    private bool timeStop;
    private bool gameStart;

    public GameObject firstMap;
    public GameObject secondMap;
    // Start is called before the first frame update
    private void Awake()
    {
        Time.timeScale = 0.0f; // 게임 일시 정지
    }
    void Start()
    {
        timeStop = false;
        gameStart = false;
        pointNext = 0;
        Stage = 1;
        animator = GetComponent<Animator>();
        workBlendfloat = 0.5f;
        elapsedTime = 1.0f;
        hp = 10;
        damage = false;
        breakEnemy = false;

    }

    // Update is called once per frame
    void Update()
    {
        if(hp <=0 && !timeStop)
        {
            timeStop = true;
            Time.timeScale = 0.0f; // 게임 일시 정지
        }

        if (!gameStart&&Input.GetKeyDown(KeyCode.S))//게임 시작
        {
            gameStart = true;
            Time.timeScale = 1.0f;
        }
        if(Input.GetKeyDown(KeyCode.R)) //재시작
        {
            GameObject[] g = GameObject.FindGameObjectsWithTag("Map");
            foreach(GameObject go in g) 
            {
                Destroy(go);
            }
            Instantiate(firstMap, new Vector3(0,0,0), Quaternion.identity);
            Instantiate(secondMap, new Vector3(64, 0.51f, 0), Quaternion.identity);
            hp = 10;
            pointNext = 0;
            Time.timeScale = 1.0f;
        }
        if (Input.GetKeyDown(KeyCode.Escape))//종료
        {
            Application.Quit(); 
        }
            if (pointNext !=0) //포인트가 0점 이상부터 의미 있다.
        {
            if (pointNext <= 500) ; //스테이지 1
            else if(pointNext <= 1500)  //스테이지 2
            {
                Stage = 2;
                elapsedTime = 1.2f;
            }
            else if(pointNext <= 2500)  //스테이지 3
            {
                Stage = 3;
                elapsedTime = 1.4f;
            }
            else if(pointNext <=5000)   //스테이지 4
            {
                Stage = 4;
                elapsedTime = 1.6f;
            }
            else if( pointNext <=10000) //스테이지 5
            {   
                Stage = 5;
                elapsedTime = 1.8f;
            }
            else   //스테이지 6 파이널
            {
                 Stage= 6;
                elapsedTime = 2.5f;
            }
      
        }
        AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);

        if (Input.GetKeyDown(KeyCode.Space)) //점프 입력
        {
            animator.SetBool("Jump", true);
        }

        if (Input.GetKeyUp(KeyCode.A))   //점프 애니메이션 관련해서 떨어지거나 올라가는 중이거나 둘 중 하나일때만 점프 공격 이벤트의 트리거 활성화.
        {
            if (animator.GetBool("Jump") || animator.GetBool("Fall"))//둘 중 하나라도 true이면 공중에 있는 상태
            {
                animator.SetTrigger("JumpAtack");
            }
            else if(!animator.GetBool("Jump") && !animator.GetBool("Fall")) //둘다 false이면 땅에 닿아있는 상태
            {
                animator.SetBool("Atack", true);
            }
        }

        if (Input.GetKey(KeyCode.RightArrow))   //맵의 전체 이동 비율 및 애니메이션 블랜드 트리 값 조절.
        {
            if  (workBlendfloat < 1.0f)
            {
                workBlendfloat += Time.deltaTime*0.5f;
            }
            else if (workBlendfloat >= 1.0f) 
            {
                workBlendfloat = 1.0f;
            }
        }
        if (Input.GetKey(KeyCode.LeftArrow))
        {
            if (workBlendfloat > 0.0f)
            {
                workBlendfloat -= Time.deltaTime*0.5f;
            }
            else if(workBlendfloat <= 0.0f) 
            {
                workBlendfloat = 0.0f;
            }
        }

        if (Input.GetKey(KeyCode.DownArrow) && !animator.GetBool("Jump") && !animator.GetBool("Fall"))  //땅에 닿아있을때 아래키를 누르면 슬라이딩을 한다.
        {
            animator.SetBool("Sliding", true);
        }
        else
        {
            animator.SetBool("Sliding", false);
        }
        if(stateInfo.IsName("Player_Atack"))
        {
            if (stateInfo.normalizedTime >= 1.0f)
            {
                animator.SetBool("Atack", false);
            }
        }

        animator.SetFloat("WorkBlend", workBlendfloat);

        animator.speed = 1.0f + elapsedTime;
    }


    public void JumpTriggerSet()    //Jump Position 애니메이션에서 이벤트로 처리해준다.
    {
        animator.SetBool("Jump", false);
        animator.SetBool("Fall", false);
    }
    public void FallTriggerSet()
    {
        animator.SetBool("Jump", false);
        animator.SetBool("Fall", true);
    }

    public void DamgeRe()   //데미지를 다시 받을 수 있는 상태로 만든다.
    {
        damage = false;
    }
    public void Damge()
    {
        hp -= 1;
    }

    public void AtackTrigger()
    {
        print("트리거 활성화");
        breakEnemy = true;
    }
    public void AtackEnd()   //공격 모션이 끝나가면 다시 종료해준다.
    {
        print("트리거 비활성화");
        breakEnemy = false;
    }
}
