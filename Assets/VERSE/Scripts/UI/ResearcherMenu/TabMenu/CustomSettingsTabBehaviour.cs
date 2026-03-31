using System;
using UnityEngine;
using VERSE;


// base type for custom environment settings
public interface ICustomEnvironmentSettings 
{ 
    public Type EnvironmentControllerType { get; } // The type/class of the controller to match them (maybe not the best solution but simple an provides freedom)
}


public abstract class CustomSettingsTabBehaviour : MonoBehaviour
{
    [field: SerializeField]
    public string TabName { get; private set; } = "Give this tab a name in the editor";

    [field: SerializeField]
    public bool UniqueTab { get; private set; }

    public abstract ICustomEnvironmentSettings GetSettings();

    public abstract void SetSettings(ICustomEnvironmentSettings customEnvironmentSettings);
}
