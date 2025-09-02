using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    // PlayerContorller @플레이어 스크립트

    Rigidbody rigid;
    PlayerMove playerMove;
    Mouse mouse;

    public int curAmmo; // 현재 탄약
    public int remAmmo; // 남은 탄약
    public int maxAmmo; // 최대 탄약

    public float speedVal = 0f;
    public float jumpVal = 10f;
    public float reloadTime = 2.5f;
    public float horizontal;
    public float vertical;

    public bool isJump = false;
    public bool isMove = false;

    public Vector3 playerDir;

    void Awake()
    {
        rigid = GetComponent<Rigidbody>();
        playerMove = GetComponent<PlayerMove>();
        mouse = GetComponent<Mouse>();

        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        horizontal = Input.GetAxis("Horizontal"); // X축 이동(좌우 이동)
        vertical = Input.GetAxis("Vertical"); // Z축 이동(앞뒤 이동)

        playerMove.Move(horizontal, vertical, Time.deltaTime);
        playerMove.Walk();
        playerMove.Jump(rigid, jumpVal);
    }
}
