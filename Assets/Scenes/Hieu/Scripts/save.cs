using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor.Experimental.RestService;
using UnityEngine;
using UnityEngine.UI;

public class save : MonoBehaviour
{
    private SkinnedMeshRenderer CurrentMaterial;
    public Material[] skinPlayer;        
    //private GameObject Player;
    public Button[] buttons;
    private string name;
    private void Awake()
    {                
        CurrentMaterial = GameObject.Find("Character_Bandit_Male_011").GetComponent<SkinnedMeshRenderer>();               
    }
    private void Start()
    {
        updateskin();    
        for (int i = 0; i < skinPlayer.Length; i++)
        {
            if (buttons.Length>0)
            {
                int index = i;
                buttons[i].onClick.AddListener(() => changSkin(index));
            }
        }      
    }    
    private void changSkin(int indext)
    {
        updateskin();
        CurrentMaterial.material = skinPlayer[indext];        
        SaveSkin(indext);        
    }
    private void updateskin()
    {
        string jsonstring = PlayerPrefs.GetString("skindata");
        playerSkin playerSkin = JsonUtility.FromJson<playerSkin>(jsonstring);
        Debug.Log("SKindata : "+playerSkin);
        Debug.Log(PlayerPrefs.GetString("Name"));        
        Debug.Log(PlayerPrefs.GetString("skindata"));
        dataskin dataskin = playerSkin.skin.FirstOrDefault(x => x.name == PlayerPrefs.GetString("Name"));        
        if (dataskin != null)
        {
            CurrentMaterial.material = skinPlayer[dataskin.index];
        }
        else
        {
            CurrentMaterial.material = skinPlayer[1];
            dataskin data = new dataskin { name = PlayerPrefs.GetString("Name"), index = PlayerPrefs.GetInt("sk") };
            playerSkin.skin.Add(data);
            string json = JsonUtility.ToJson(playerSkin);
            Debug.Log(json);
            PlayerPrefs.SetString("skindata", jsonstring);
        }        
    }
    private void SaveSkin(int index)
    {
        PlayerPrefs.SetInt("sk",index);
        PlayerPrefs.Save();
    }
    public class playerSkin
    {
        public List<dataskin> skin = new List<dataskin>();
    }
    [Serializable]
    public class dataskin
    {
        public string name;
        public int index;
    }
}
