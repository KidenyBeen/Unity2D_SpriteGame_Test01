using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MapMove : MonoBehaviour
{
    public PlayerAnimationControl playerAnimationControl;
    GameObject playerGet;
    public float moveSpeed;
    // Start is called before the first frame update
    void Start()
    {
        moveSpeed = 10.0f;
        playerGet = GameObject.FindGameObjectWithTag("Player");
        playerAnimationControl = playerGet.GetComponent<PlayerAnimationControl>();
    }

    // Update is called once per frame
    void Update()
    {
        float moveRange = playerAnimationControl.workBlendfloat +0.5f;
        Vector3 moveLeft = new Vector3(-1.0f * moveSpeed * playerAnimationControl.elapsedTime * moveRange, 0.0f, 0.0f);
        transform.Translate(moveLeft*Time.deltaTime);
    }
}
