using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Enemy : MonoBehaviour
{
    // Enemy @적 스크립트

    public int hp;
    public int maxHp;
    public Text Hp;

    private void Update()
    {
        if(hp <= 0) // 체력이 0보다 같거나 작으면
        {
            Destroy(this.gameObject); // 오브젝트 파괴
        }

        Hp.text = hp.ToString(); // 체력 Text 변경
    }
}
