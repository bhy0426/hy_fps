using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UI : MonoBehaviour
{
    // UI @게임 UI 스크립트

    public Text Ammo;
    public Text RecoilIndex;

    void Update()
    {
        Ammo.text = GameManager.instance.player.curAmmo + " / " + GameManager.instance.player.remAmmo;
        RecoilIndex.text = GameManager.instance.player.GetComponentInChildren<Gun>().recoilIndex.ToString();
    }
}
