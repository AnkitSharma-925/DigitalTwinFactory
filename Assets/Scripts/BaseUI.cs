using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using DG.Tweening;

public class BaseUI : MonoBehaviour
{
    [Header("Animation")]
    [SerializeField] float openTime = 1;
    [SerializeField] CanvasGroup uiCG;


    void SetUIActive(bool val)
    {
        uiCG.interactable = val;
        uiCG.blocksRaycasts = val;
    }
    public void OpenUI()
    {
        uiCG.DOFade(1, openTime).From(uiCG.alpha).OnComplete( () =>
        {
            SetUIActive(true);
        });
    }

    public void CloseUI()
    {
        SetUIActive(false);
        uiCG.DOFade(0, openTime);
    }

}

