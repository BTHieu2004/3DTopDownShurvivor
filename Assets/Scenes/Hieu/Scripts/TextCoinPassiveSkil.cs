using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TextCoinPassiveSkil : Singleton<TextCoinPassiveSkil>
{
    [SerializeField] private TextMeshProUGUI TextCoinPassiveSkill;
    public void coinPassiveSkill()
    {
        //TextCoinPassiveSkill.text = "x " + PlayerPrefs.GetInt("SaveCoin").ToString();
    }
}
