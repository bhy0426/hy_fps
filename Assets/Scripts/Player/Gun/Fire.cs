using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Fire : MonoBehaviour
{
    public Gun gun;

    // Ray를 쏘고 Ray와 닿는 부분에 총알 자국 생성 및 적 오브젝트 체력 감소
    public IEnumerator GunFire(Transform aim, GameObject bulletMark, Transform transform)
    {
        Ray ray = new Ray(aim.position, aim.forward * 200f); // aim 오브젝트 중앙에 긴 Ray 생성
        RaycastHit hit; // Ray와 충돌한 오브젝트를 담을 변수

        if (Physics.Raycast(ray, out hit)) // Ray가 닿으면 Ray와 닿은 모든 오브젝트 저장
        {
            if (hit.collider.gameObject.tag == "Enemy") // 만약 적이면 적 hp 감소
            {
                hit.collider.GetComponent<Enemy>().hp -= 1; // 적 hp -= 1
            }
            else
            {
                GameObject bullet = Instantiate(bulletMark, transform.position, transform.rotation); // 총알 자국 생성
                bullet.transform.position = hit.point; // 총알 자국 위치
                //Debug.Log("hit : " + hit.point);
            }
        }
        GameManager.instance.player.curAmmo--; // 현재 탄약 감소

        // 0.1초가 지나면 다시 사격 가능
        gun.isShoot = true;
        yield return new WaitForSeconds(0.1f);
        gun.isShoot = false;
    }
}
