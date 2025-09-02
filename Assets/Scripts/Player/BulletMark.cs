using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletMark : MonoBehaviour
{
    // BulletMark @총알 자국 스크립트, 일정 시간이 지나면 사라지게 만드는 기능

    MeshRenderer meshRenderer;

    private void Awake()
    {
        meshRenderer = GetComponent<MeshRenderer>();
    }

    private void Update()
    {
        if(meshRenderer.material.color.a > 0) // 머터리얼의 alpha 값이 0보다 크면
        {
            //StartCoroutine(Transparent()); // 코루틴 실행
        }
        else // 아니면
        {
            gameObject.SetActive(false); // 오브젝트 비활성화
        }
    }
    
    // 코루틴 Transparent(), 머터리얼의 alpha 값을 감소
    IEnumerator Transparent()
    {
        float alpha = meshRenderer.material.color.a; // 머터리얼 alpha 값을 alpha 변수에 대입
        alpha -= 0.01f; // alpha 값을 0.01 감소(최대 1)
        yield return new WaitForSeconds(0.05f); // 4초가 지나면
        meshRenderer.material.color = new Color(0, 0, 0, alpha); // 머터리얼에 다시 alpha 값 대입
    }
}
