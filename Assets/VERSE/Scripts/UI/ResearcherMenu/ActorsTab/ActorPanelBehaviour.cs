using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ActorPanelBehaviour : MonoBehaviour
{
    [field: SerializeField]
    public TMP_InputField ParticipantName { get; set; }

    [field: SerializeField]
    public Button RemoveButton { get; set; }
}
