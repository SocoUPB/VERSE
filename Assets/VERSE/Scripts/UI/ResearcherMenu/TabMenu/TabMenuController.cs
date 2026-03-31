using System;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using VERSE;

public class TabMenuController : MonoBehaviour
{
    [field: SerializeField]
    private TabToggleBehaviour TabTogglePrefab { get; set; }


    [field: SerializeField]
    private GameObject ActorSettingsTabPrefab { get; set; } //remove

    [field: SerializeField]
    public List<TabToggleBehaviour> TabToggles { get; private set; }

    [field: SerializeField]
    public ToggleGroup TabToggleGroup { get; set; }

    [field: SerializeField]
    private RectTransform ScrollArea { get; set; }

    [field: SerializeField]
    private ScrollRect ScrollRect { get; set; }


    private float ScrollAreaInitialSize { get; set; }

    private RectTransform RectTransform { get; set; }

    private int CustomTabsStartIndex { get; set; } = 2;

    private int SocialActorSettingsTabsStartIndex { get; set; } = 4;

    private int CurrentlyAddedCustomTabs { get; set; }

    private int CurrentlyAddedSocialActorSettingsTabs { get; set; }

    public int ActiveTabIndex { get; set; } = 0;


    void Start()
    {
        RectTransform = GetComponent<RectTransform>();
        ScrollRect.verticalNormalizedPosition = 1f;
        ScrollAreaInitialSize = ScrollArea.sizeDelta.x;
        TabToggles[ActiveTabIndex].SetMenuTabActive(true);
    }


    private void Update()
    {
        if ((Input.GetKeyDown(KeyCode.Tab) && (Input.GetKey(KeyCode.LeftShift)) || Input.GetKeyUp(KeyCode.UpArrow))) 
        {
            PreviousTab();
        }
        else if (Input.GetKeyDown(KeyCode.Tab) || Input.GetKeyUp(KeyCode.DownArrow))
        {
            NextTab();
        }
    }



    public void UpdateTabs(List<CustomSettingsTabBehaviour> customTabList)
    {
        Debug.Log("update tabs claled?>");
        for (int i = CustomTabsStartIndex; i < CurrentlyAddedCustomTabs + CustomTabsStartIndex; i++)
        {
            Destroy(TabToggles[i].gameObject);
        }
        TabToggles.RemoveRange(CustomTabsStartIndex, CurrentlyAddedCustomTabs);

        CurrentlyAddedCustomTabs = customTabList.Count;

        for (int i = 0; i < customTabList.Count; i++)
        {
            TabToggleBehaviour tabToggle = Instantiate(TabTogglePrefab, ScrollArea);
            tabToggle.GetComponent<Toggle>().group = TabToggleGroup;
            tabToggle.Text.text = customTabList[i].TabName;
            tabToggle.transform.SetSiblingIndex(i + CustomTabsStartIndex);
            tabToggle.TabIndex = i + CustomTabsStartIndex;
            tabToggle.Tab = customTabList[i].gameObject;
            tabToggle.TabMenuController = this;
            TabToggles.Insert(i + CustomTabsStartIndex, tabToggle);
        }
        
        for (int i = CustomTabsStartIndex + CurrentlyAddedCustomTabs; i < TabToggles.Count; i++) 
        {
            TabToggles[i].TabIndex = i;
        }
    }
    


    public void AddActorSettingsTabToggle(GameObject tab, TMP_InputField.OnChangeEvent actorNameChanged) 
    {
        int tabIndex = SocialActorSettingsTabsStartIndex + CurrentlyAddedCustomTabs + CurrentlyAddedSocialActorSettingsTabs;

        TabToggleBehaviour tabToggle = Instantiate(TabTogglePrefab, ScrollArea);
        tabToggle.GetComponent<Toggle>().group = TabToggleGroup;
        tabToggle.transform.SetSiblingIndex(tabIndex);
        tabToggle.TabIndex = tabIndex;
        tabToggle.Tab = tab;
        tabToggle.TabMenuController = this;

        actorNameChanged.AddListener((name) => tabToggle.Text.text = $"{name}");       
        TabToggles.Insert(tabIndex, tabToggle);

        for (int i = tabIndex + 1; i < TabToggles.Count; i++)
        {
            TabToggles[i].TabIndex = i;
        }

        CurrentlyAddedSocialActorSettingsTabs++;
    }


    public void NextTab() 
    {
        Debug.Log($"Current index {ActiveTabIndex}, now plus 1, tab list size {TabToggles.Count}");
        if (ActiveTabIndex == TabToggles.Count - 1) return;

        TabToggles[ActiveTabIndex].SetMenuTabActive(false);
        TabToggles[ActiveTabIndex +1].SetMenuTabActive(true);
    }


    public void PreviousTab()
    {
        Debug.Log($"Current index {ActiveTabIndex}, now minus 1, tab list size {TabToggles.Count}");
        if (ActiveTabIndex == 0) return;

        TabToggles[ActiveTabIndex].SetMenuTabActive(false);
        TabToggles[ActiveTabIndex - 1].SetMenuTabActive(true);
    }

  
    public void RemoveActorSettingsTabToggle(int index)
    {
        int tabMenuIndex = SocialActorSettingsTabsStartIndex + CurrentlyAddedCustomTabs + CurrentlyAddedSocialActorSettingsTabs + (index - CurrentlyAddedSocialActorSettingsTabs);
        TabToggles[tabMenuIndex].gameObject.SetActive(false);
        Destroy(TabToggles[tabMenuIndex].gameObject);
        TabToggles.RemoveAt(tabMenuIndex);
        CurrentlyAddedSocialActorSettingsTabs--;
    }

    /*

    public void OnPointerEnter(PointerEventData eventData)
    {
        DOTween.To(() => ScrollArea.sizeDelta, x => ScrollArea.sizeDelta = x, new Vector2(RectTransform.sizeDelta.x - 10, ScrollArea.sizeDelta.y), duration: 0.4f);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        DOTween.To(() => ScrollArea.sizeDelta, x => ScrollArea.sizeDelta = x, new Vector2(ScrollAreaInitialSize, ScrollArea.sizeDelta.y), duration: 0.4f);
    }
    */
}
