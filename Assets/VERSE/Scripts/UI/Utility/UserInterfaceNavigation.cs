using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UserInterfaceNavigation : MonoBehaviour
{
    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            Selectable selected = EventSystem.current.currentSelectedGameObject?.GetComponent<Selectable>();
            GameObject nextSelected = Input.GetKey(KeyCode.LeftShift) ? selected?.FindSelectableOnUp()?.gameObject : selected?.FindSelectableOnDown()?.gameObject;

            if (nextSelected != null) EventSystem.current.SetSelectedGameObject(nextSelected);
        }
    }
}
