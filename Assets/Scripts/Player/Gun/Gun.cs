using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Gun : MonoBehaviour
{
    // Gun @플레이어 Gun 스크립트, 총에 관한 스크립트

    public Transform Cam;
    public Transform aim;
    public Fire fire;
    public Reload reload;
    public GameObject bulletMark;
    public AudioSource audioSource;

    public Vector3[] recoilPattern = new Vector3[25];
    public int recoilIndex = 0;
    public bool isShoot = false; // 사격 중인지
    public bool isMoving;

    private void Awake()
    {
        
    }

    void Update() 
    {
        if (Input.GetKey(KeyCode.Mouse0)) // 마우스 왼쪽 버튼을 누르고 있을 때
        {
            if (GameManager.instance.player.curAmmo > 0) // 남은 탄약이 있으면
            {
                if (!isShoot) // 사격 중이 아니면
                {
                    StartCoroutine(fire.GunFire(aim, bulletMark, transform)); // 코루틴 실행
                    recoilIndex++;
                }
            }
            else
            {
                //StartCoroutine(reload.GunReload()); // 자동 재장전
            }
        }
        else // 마우스 왼쪽 버튼을 누르고 있지 않을 때
        {
            if(Input.GetKeyDown(KeyCode.R))
            {
                StartCoroutine(reload.GunReload()); // 재장전
            }
        }
        if (!GameManager.instance.player.isMove && !Input.GetKey(KeyCode.W) && !Input.GetKey(KeyCode.S) && !Input.GetKey(KeyCode.A) && !Input.GetKey(KeyCode.D))
            isMoving = false;
        else
            isMoving = true;

        if (isShoot) // 사격 중일 때 계속 호출
        {
            // 카메라, 총, 총알 궤적 오브젝트가 반동패턴을 따라가게끔 각도 조정
            float accurRangeX;
            float accurRangeY;
            float stayAccuracy = 2f; // 가만히 있을 때 난수(x, y) 범위
            float moveAccuracy = 25f; // 움직일 때 난수(x, y) 범위

            if (!isMoving) // 움직이지 않으면
            {
                Debug.Log("isStay");
                accurRangeX = Random.Range(-stayAccuracy, stayAccuracy);
                accurRangeY = Random.Range(-stayAccuracy, stayAccuracy);
                Vector3 accuracy = new Vector3(recoilPattern[recoilIndex].x + accurRangeX, recoilPattern[recoilIndex].y + accurRangeY, 0f);
                //Cam.localEulerAngles += Vector3.Lerp(Vector3.zero, accuracy * 2f, Time.deltaTime * 2f);
                //aim.localEulerAngles += Vector3.Lerp(Vector3.zero, accuracy * 4f, Time.deltaTime * 2f);
                //transform.localEulerAngles += Vector3.Lerp(Vector3.zero, accuracy * 4f, Time.deltaTime * 2f);
                Cam.localEulerAngles += Vector3.Lerp(Vector3.zero, accuracy * 2f, Time.deltaTime * 2f);
                aim.localEulerAngles += Vector3.Lerp(Vector3.zero, accuracy * 4f, Time.deltaTime * 2f);
                transform.localEulerAngles += Vector3.Lerp(Vector3.zero, accuracy * 4f, Time.deltaTime * 2f);
            }
            else
            {
                Debug.Log("isRunning");
                accurRangeX = Random.Range(-30, 31);
                accurRangeY = Random.Range(-30, 31);
                Vector3 accuracy = new Vector3(accurRangeX, accurRangeY, 0f);
                //Cam.localEulerAngles += Vector3.Lerp(Vector3.zero, accuracy * 2f, Time.deltaTime * 2f);
                //aim.localEulerAngles += Vector3.Lerp(Vector3.zero, accuracy * 4f, Time.deltaTime * 2f);
                //transform.localEulerAngles += Vector3.Lerp(Vector3.zero, accuracy * 4f, Time.deltaTime * 2f);
                Cam.localEulerAngles += Vector3.Lerp(Vector3.zero, accuracy, Time.deltaTime * 2f);
                aim.localEulerAngles += Vector3.Lerp(Vector3.zero, accuracy * 4f, Time.deltaTime * 2f);
                transform.localEulerAngles += Vector3.Lerp(Vector3.zero, accuracy * 4f, Time.deltaTime * 2f);
            }
        }
        else
        {
            // 카메라, 총, 총알 궤적 오브젝트의 각도를 0으로 서서히 조정
            Cam.localRotation = Quaternion.Lerp(Cam.localRotation, Quaternion.identity, Time.deltaTime * 15f);
            aim.localRotation = Quaternion.Lerp(aim.localRotation, Quaternion.identity, Time.deltaTime * 15f);
            transform.localRotation = Quaternion.Lerp(transform.localRotation, Quaternion.identity, Time.deltaTime * 15f);
        }

        if (Vector3.Distance(Vector3.zero, Cam.localEulerAngles) <= 0.5f) // 각도가 0이면 recoilIndex를 0으로 대입
        {
            recoilIndex = 0;
        }
    }
}
