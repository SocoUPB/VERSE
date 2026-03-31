using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using VERSE;

public class ClientMenuController : MonoBehaviour
{
    [field: SerializeField]
    private Transform ClientScrollArea { get; set; }

    [field: SerializeField]
    private GameObject ClientPanelPrefab { get; set; }

    private List<ClientPanel> ClientPanels { get; set; } = new List<ClientPanel>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        NetworkManager.OnNetworkClientInterfaceSpawned.AddListener(AddClient);
        NetworkManager.OnNetworkClientInterfaceDespawned.AddListener(RemoveClient);

        foreach (var client in NetworkManager.GetNetworkClientInterfaces()) 
        { 
            AddClient(client);
        }
    }


    private void AddClient(NetworkClientInterface networkClientInterface) 
    {
        if (networkClientInterface.ClientType == ClientType.Researcher) return;

        ClientPanel clientPanel = Instantiate(ClientPanelPrefab, ClientScrollArea.transform).GetComponent<ClientPanel>();
        clientPanel.Username = networkClientInterface.Username;
        clientPanel.NetworkClientInterface = networkClientInterface; 
        ClientPanels.Add(clientPanel);
        ClientScrollArea.gameObject.SetActive(true);
    }


    private void RemoveClient(NetworkClientInterface networkClientInterface) 
    {
        foreach (ClientPanel clientPanel in ClientPanels)
        {
            if (clientPanel.Username == networkClientInterface.Username)
            {
                Destroy(clientPanel.gameObject);
                ClientPanels.Remove(clientPanel);
                break;
            }
        }
        
        if (ClientPanels.Count == 0) { ClientScrollArea.gameObject.SetActive(false); }
    }
}
