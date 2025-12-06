using UnityEngine;
using System.Collections.Generic;
using System;
using UnityEngine.Experimental.GlobalIllumination;
public class TargetController : MonoBehaviour
{

    public static event Action<RuntimeStats> OnTargetChanged;

    private RuntimeStats _currentTargetConfig;

    private void OnEnable()
    {
        IconsUIController.OnPlayerChanged += SetTarget;
    }

    private void OnDisable()
    {
        IconsUIController.OnPlayerChanged -= SetTarget;
    }
    
    
    
    
    public void Init(List<RuntimeStats> teamConfig)
    {
        foreach (var figurine in teamConfig)
        {
            Debug.Log(figurine.Config.Icon);
            _currentTargetConfig = figurine;
            SetTarget(_currentTargetConfig);
            Debug.Log($"Переменная текущей фигурки из таргетКонтрол это {_currentTargetConfig}");
            break;
        }
    }

    private void SetTarget(RuntimeStats config)
    {
        _currentTargetConfig = config;
        OnTargetChanged?.Invoke(config);        
    }

    public RuntimeStats CurrentTargetConfig => _currentTargetConfig;
}
