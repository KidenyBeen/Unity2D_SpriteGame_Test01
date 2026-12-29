using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UI : MonoBehaviour
{
    GameObject player;
    PlayerAnimationControl playerAnimationControl;
    public TextMeshProUGUI textProObject;
    public TextMeshProUGUI textProHP;
    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        playerAnimationControl = player.GetComponent<PlayerAnimationControl>();
    }

    // Update is called once per frame
    void Update()
    {
        textProObject.text = playerAnimationControl.pointNext.ToString();
        textProHP.text = ("HP:")+playerAnimationControl.hp.ToString();
    }
}
