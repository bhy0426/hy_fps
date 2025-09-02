using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    // PlayerMove @플레이어 이동 스크립트
    Rigidbody rigid;
    public float maxSpeed;
    public float walkSpeed;

    private void Awake()
    {
        rigid = GetComponent<Rigidbody>();
    }

    public void Move(float moveX, float moveZ, float time)
    {
        Vector3 dir = new Vector3(moveX, 0, moveZ); // 플레이어가 다음에 향할 방향
        //if(rigid.velocity.magnitude >= 10f)
        //{
        //    transform.Translate(dir.normalized * time * GameManager.instance.player.speedVal);
        //}
        //else
        //{
        //    rigid.AddRelativeForce(dir.normalized * GameManager.instance.player.speedVal, ForceMode.Acceleration);
        //}
        if (GameManager.instance.player.horizontal != 0 || GameManager.instance.player.vertical != 0) // 버튼을 누르고 있으면
        {
            StartCoroutine(SpeedControl(0.25f));
            GameManager.instance.player.playerDir = dir; // 현재 방향을 playerDir에 저장
            transform.Translate(dir.normalized * time * GameManager.instance.player.speedVal); // 플레이어 이동
        }
        else // 아니면
        {
            // 방향키를 떼기 전 방향으로 점점 느리게 이동
            StartCoroutine(SpeedControl(-1f));
            transform.Translate(GameManager.instance.player.playerDir.normalized * time * GameManager.instance.player.speedVal); // 플레이어 이동
        }
    }

    public void Walk()
    {
        if(Input.GetKey(KeyCode.LeftShift))
        {
            GameManager.instance.player.speedVal = walkSpeed;
            GameManager.instance.player.isMove = true;
        }
        else if (Input.GetKeyUp(KeyCode.LeftShift))
        {
            GameManager.instance.player.speedVal = maxSpeed;
            GameManager.instance.player.isMove = false;
        }
    }

    public void Jump(Rigidbody rigid, float jumpVal)
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            GameManager.instance.player.isJump = true;
            rigid.useGravity = false;
            Invoke("JumpCooldown", 0.2f);
        }

        if(GameManager.instance.player.isJump)
        {
            transform.Translate(Vector3.up * Time.deltaTime * jumpVal);
            GameManager.instance.player.isMove = true;
        }
    }

    void JumpCooldown()
    {
        GameManager.instance.player.isJump = false;
        GameManager.instance.player.isMove = false;
        rigid.useGravity = true;
    }

    //public void Move(float moveX, float moveZ, float time)
    //{
    //    Vector3 dir = new Vector3(moveX, 0, moveZ); // 플레이어가 다음에 향할 방향
    //    transform.Translate(dir.normalized * time * GameManager.instance.player.speedVal); // 플레이어 이동
    //    //rigid.AddRelativeForce(dir, ForceMode.Impulse);
    //}

    public IEnumerator SpeedControl(float value)
    {
        if (Mathf.Sign(value) > 0 ? GameManager.instance.player.speedVal < maxSpeed : GameManager.instance.player.speedVal > 0f)
        {
            yield return new WaitForSeconds(0.05f);
            GameManager.instance.player.speedVal += value;
            print("success");
        }

        if(GameManager.instance.player.speedVal <= 0)
        {
            GameManager.instance.player.speedVal = 0;
        }
        else if(GameManager.instance.player.speedVal > maxSpeed)
        {
            GameManager.instance.player.speedVal = maxSpeed;
        }
    }
}
