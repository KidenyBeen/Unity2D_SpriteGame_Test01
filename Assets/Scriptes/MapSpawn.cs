using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class MapSpawn : MonoBehaviour
{
    public Transform nextTransform; //다음 맵을 스폰할 위치.
    public MapSpanwContral map;
    public PlayerAnimationControl playerAnimationControl;   //stage 정보가 여기 담겨있어서 가져온다. 플레이어는 prefab으로 저장되어있어 미리 넣어둔다.
    GameObject playerGet;

    public GameObject[] flyEnemy;   //공중 몹 종류
    public GameObject[] groundEnemy;    //땅에 나오는 몹 종류
    public GameObject Obstacle; //장애물

    public Transform[] flySpawnPosition;    // 스폰할 위치
    public Transform[] groundSpawnPosition;
    public Transform[] obstacleSpawnPosition;

    public int Count;
    //스폰을 할지 말지 등등 맵에 랜덤하게 선택하고 위치 또한 랜덤하게 배치 될 것이다. 그리고 각 맵의 공중, 장애물, 땅 몹 들은 각 종류에 1개씩만 스폰 할 예정이다.
    private bool flyOn; //true이면 스폰 위치 중 랜덤하게 선택해서 스폰할 것이다.
    private bool groundOn;
    private bool obstacleOn;

    private bool SpawnActive; //한 번 만 다음 맵을 스폰해야함으로 true -> false로 교체. 이후 변동하지 않는다.
    // Start is called before the first frame update
    void Start()
    {
        
        playerGet = GameObject.FindGameObjectWithTag("Player");
        playerAnimationControl =  playerGet.GetComponent<PlayerAnimationControl>();
        map = playerGet.GetComponent<MapSpanwContral>();
        spawn();
        SpawnActive = true;
    }
    void spawn()
    {
        print(Count++);
        int flyCount = flyEnemy.Length;
        int groundCount = groundEnemy.Length;
        int flyPositions = flySpawnPosition.Length;
        int groundPositions = groundSpawnPosition.Length;
        int obstaclePositions = obstacleSpawnPosition.Length;

        int radomInt = UnityEngine.Random.Range(0, 10);  //내가 기억하기론 원래 그냥 Random.Range가 가능한데 모호하다고 UnityEngine이름 붙혀줘야한다네?
        if (radomInt <= 4)
        {
            flyOn = true;
        }
        else
        {
            flyOn = false;
        }
        radomInt = UnityEngine.Random.Range(0, 10);  //
        if (radomInt <= 4)
        {
            groundOn = true;
        }
        else
        {
            groundOn = false;
        }
        radomInt = UnityEngine.Random.Range(0, 10);
        if (radomInt <= 4)
        {
            obstacleOn = true;
        }
        else
        {
            obstacleOn = false;
        }
        if (flyOn)   //공중 몹을 만들면
        {
            int randomIndex = UnityEngine.Random.Range(0, flyCount);
            int randomPositionIndex = UnityEngine.Random.Range(0, flyPositions);
            GameObject fly = Instantiate(flyEnemy[randomIndex], flySpawnPosition[randomPositionIndex].position, flySpawnPosition[randomPositionIndex].rotation);
            fly.transform.parent = this.transform;  //MapMove로 같이 움직이기 위해서 부모를 현재 객체로 지정
        }
        if (groundOn) //땅 몹을 만들면
        {
            int randomIndex = UnityEngine.Random.Range(0, groundCount);
            int randomPositionIndex = UnityEngine.Random.Range(0, groundPositions);
            GameObject ground = Instantiate(groundEnemy[randomIndex], groundSpawnPosition[randomPositionIndex].position, groundSpawnPosition[randomPositionIndex].rotation);
            ground.transform.parent = this.transform;
        }
        if (obstacleOn)//장애물을 만들면.
        {
            int randomPositionIndex = UnityEngine.Random.Range(0, obstaclePositions);
            GameObject obstacle = Instantiate(Obstacle, obstacleSpawnPosition[randomPositionIndex].position, obstacleSpawnPosition[randomPositionIndex].rotation);
            obstacle.transform.parent = this.transform;
        }
    }
    // Update is called once per frame
    void Update()
    {
       if(transform.position.x <= 0 && SpawnActive)    //월드 중심을 지나갔다는 의미.
        {
            Instantiate(map.mapObjects[playerAnimationControl.Stage - 1], nextTransform.position, nextTransform.rotation,null);
            
             SpawnActive = false;
        }
       if(transform.position.x <= -40.0f) //정확히 화면 밖을 나가는건 -38.7f 좌표이지만 Destroy함수가 완전히 바로 오브젝트를 삭제하는 것이 아니기에 카메라에 보이는 모습에 이상한점을 없애기 위해서 살짝 더 멀리 갔을 경우.
        {
            Destroy(gameObject);
        }
    }
}
