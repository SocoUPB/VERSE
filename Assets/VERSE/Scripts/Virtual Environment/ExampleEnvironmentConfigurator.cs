using Fusion;
using UnityEngine;

public class ExampleEnvironmentConfigurator : VirtualEnvironmentController
{
    [field: SerializeField]
    private NetworkEnvironmentObject NetworkedPlant { get; set; }

    [field: SerializeField]
    private GameObject NonNetworkedPlant { get; set; }


    public override void Setup(ICustomEnvironmentSettings environmentSettings)
    {
        CustomTabExampleSettings settings = (CustomTabExampleSettings)environmentSettings;

        NonNetworkedPlant.SetActive(!settings.DisableNonNetworkedPlant);
        NetworkedPlant.Disabled = settings.DisableNonNetworkedPlant;
    }
}
