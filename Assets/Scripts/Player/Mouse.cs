using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Mouse : MonoBehaviour
{
    // MouseController @마우스 관련 함수 스크립트
    // 플레이어가 상하로 회전하면 안되기 때문에
    // 카메라 좌우 회전은 플레이어 스크립트에서,
    // 카메라 상하 회전은 플레이어 팔 스크립트에서 작성
    public float mouseSens;
    public Transform player;
    public Transform playerArm;

    public void Update()
    {
        float mouseX = Input.GetAxis("Mouse X"); // 마우스 X값
        float mouseY = Input.GetAxis("Mouse Y");  // 마우스 Y값

        RotateToMouse(player, mouseX, 0); // 플레이어 오브젝트 좌우 회전
        RotateToMouse(playerArm, 0, mouseY); // 플레이어 팔 오브젝트 상하 회전
    }

    public void RotateToMouse(Transform targetTransform, float mouseX, float mouseY)
    {
        Vector3 rotation = new Vector3(-mouseY, mouseX, 0); // -mouseY는 X축(상하) 회전, mouseX는 Y축(좌우) 회전
        targetTransform.eulerAngles += rotation * mouseSens; // rotation의 값만큼 transform의 회전 값에 더해줌
    }
}
