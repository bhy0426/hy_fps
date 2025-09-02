using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Reload : MonoBehaviour
{
    public Gun gun;

    // R키를 누르면 재장전
    public IEnumerator GunReload()
    {
        if (GameManager.instance.player.remAmmo > 0 && GameManager.instance.player.curAmmo != 25)
        {
            // curAmmo 변수에 현재 탄약을 저장하고 현재 탄약을 0으로
            GameManager.instance.player.remAmmo += GameManager.instance.player.curAmmo;
            GameManager.instance.player.curAmmo = 0;
            
            yield return new WaitForSeconds(GameManager.instance.player.reloadTime);
        
            if (GameManager.instance.player.remAmmo >= 25)
            {
                GameManager.instance.player.remAmmo -= 25;
                GameManager.instance.player.curAmmo = 25;
            }
            else
            {
                int remAmmo = GameManager.instance.player.remAmmo;
                GameManager.instance.player.remAmmo = 0;
                GameManager.instance.player.curAmmo = remAmmo;
            }
            gun.recoilIndex = 0;
        }
    }
}
