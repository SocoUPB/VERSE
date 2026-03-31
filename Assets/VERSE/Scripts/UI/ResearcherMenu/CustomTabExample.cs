using System;
using Newtonsoft.Json;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class CustomTabExample : CustomSettingsTabBehaviour
{
    [field: SerializeField]
    public Toggle ToggleNetworkedPlant { get; set; }

    [field: SerializeField]
    public Toggle ToggleNonNetworkedPlant { get; set; }


    public override ICustomEnvironmentSettings GetSettings()
    {
        return new CustomTabExampleSettings()
        {
            EnvironmentControllerType = typeof(ExampleEnvironmentConfigurator),
            DisableNetworkedPlant = ToggleNetworkedPlant.isOn,
            DisableNonNetworkedPlant = ToggleNonNetworkedPlant.isOn
        };
    }

    public override void SetSettings(ICustomEnvironmentSettings customEnvironmentSettings)
    {
        Debug.Log(customEnvironmentSettings);
        
        CustomTabExampleSettings settings = (CustomTabExampleSettings)customEnvironmentSettings;
        ToggleNetworkedPlant.isOn = settings.DisableNetworkedPlant;
        ToggleNonNetworkedPlant.isOn = settings.DisableNonNetworkedPlant;
    }
}

public struct CustomTabExampleSettings : ICustomEnvironmentSettings 
{
    public Type EnvironmentControllerType { get; init; }
    public bool DisableNetworkedPlant { get; init; }
    public bool DisableNonNetworkedPlant { get; init; }
}
