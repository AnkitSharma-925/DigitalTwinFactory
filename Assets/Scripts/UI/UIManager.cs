using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    [SerializeField] OverviewUI overviewUI;
    [SerializeField] FactoryUI factoryUI;
    [SerializeField] ZoneUI ZoneUI;


    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

    }

    private void Start()
    {
        ToOverviewUI();
    }


    public void ToFactoryUI()
    {
        factoryUI.OpenUI();
        overviewUI.CloseUI();
    }
    public void ToOverviewUI()
    {
        factoryUI.CloseUI();
        overviewUI.OpenUI();
        overviewUI.Populate();
    }

    public void Exit()
    {
        Application.Quit();
    }
}

