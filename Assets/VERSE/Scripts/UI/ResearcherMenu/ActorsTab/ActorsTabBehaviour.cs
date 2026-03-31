using System.Collections.Generic;
using TMPro;
using UnityEngine;
using VERSE;

public class ActorsTabBehaviour : MonoBehaviour
{
    [field: SerializeField]
    private ActorPanelBehaviour ActorPanelPrefab { get; set; }

    [field: SerializeField]
    private ResearcherMenuController ResearcherMenu { get; set; }

    [field: SerializeField]
    private SummaryTabBehaviour SummaryTab { get; set; }

    [field:  SerializeField]
    private Transform ActorPanelScrollArea { get; set; }

    [field: SerializeField]
    private TMP_Text NumberParticipantsText { get; set; } 

    private List<ActorPanelBehaviour> ActorPanels { get; set; } = new List<ActorPanelBehaviour>();

    private int maxActors;

    public void UpdateTab(int maxNumParticipants)
    {
        if(maxNumParticipants < ActorPanels.Count) 
        {
            ActorPanels.RemoveRange(maxNumParticipants, ActorPanels.Count - maxNumParticipants);
        }
        maxActors = maxNumParticipants;
        NumberParticipantsText.text = $"{ActorPanels.Count}/{maxActors} Actors";
    }



    public void AddActor(string name) 
    {
        if (ActorPanels.Count == maxActors) { return; }

        ActorPanelBehaviour actorPanel = Instantiate(ActorPanelPrefab, ActorPanelScrollArea).GetComponent<ActorPanelBehaviour>();
        ActorPanels.Add(actorPanel);
        actorPanel.RemoveButton.onClick.AddListener(() => RemoveActor(actorPanel));

        ResearcherMenu.AddActorSettingsTab(actorPanel.ParticipantName.onValueChanged);
        SummaryTab.AddParticipantSelectionPanel(actorPanel.ParticipantName.onValueChanged);

        actorPanel.ParticipantName.text = name == "Social Actor" ? $"Social Actor {ActorPanels.Count}" : name;
        NumberParticipantsText.text = $"{ActorPanels.Count}/{maxActors} Actors";
    }


    public void RemoveActor(ActorPanelBehaviour ActorSelectionPanel) 
    { 
        int index = ActorPanels.IndexOf(ActorSelectionPanel);
        ActorPanels[index].gameObject.SetActive(false);
        Destroy(ActorPanels[index].gameObject);
        ActorPanels.RemoveAt(index);
        ResearcherMenu.RemoveActorSettingsTab(index);
        SummaryTab.RemoveParticipantSelectionPanel(index);
        NumberParticipantsText.text = $"{ActorPanels.Count}/{maxActors} Actors";
    }


    public void RemoveAllActors() 
    {
        for (int i = ActorPanels.Count - 1; i == 0; i--)
        {
            RemoveActor(ActorPanels[i]);
        }
    }
}
