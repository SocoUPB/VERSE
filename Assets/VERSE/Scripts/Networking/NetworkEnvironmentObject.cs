using Fusion;
using UnityEngine;

public class NetworkEnvironmentObject : NetworkBehaviour
{
    [Networked]
    public NetworkBool Disabled { get; set; } = default(NetworkBool);

    private ChangeDetector NetworkChangeDetector { get; set; }


    public override void Spawned()
    {
        NetworkChangeDetector = GetChangeDetector(ChangeDetector.Source.SimulationState);

        // Da wir keine InitializeBeforeSpawn Callback haben bei dem DefaultNetworkSceneManager (und ich es auch nicht schreiben/erweitern will) und dieser das Spawnen von Network Objects übernimmt
        // müssen wir sowohl mit dem ChangeDetector als auch hier in Spawned den State checken und daraus erfolgende Änderungen anwenden.

        // Hier sind dann alle Calls etc. (am besten jede Sache in eine einzelne Methode packen wegen der resultierenden Code Duplikation, wenn nicht) die auch in FixedUpdateNetwork sind.
        // Ausnahme:  (Aber das ist hier ja ein Beispiel)

        gameObject.SetActive(!Disabled);
    }


    public override void FixedUpdateNetwork()
    {
        base.FixedUpdateNetwork();

        foreach (var propertyName in NetworkChangeDetector.DetectChanges(this, out var previousBuffer, out var currentBuffer)) 
        {
            switch (propertyName) 
            {
                case nameof(Disabled):
                    
                    gameObject.SetActive(!Disabled);
                    break;
            }
        }
    }
}
