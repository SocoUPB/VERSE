using TMPro;
using UnityEngine;
using VERSE;

public class ClientPanel : MonoBehaviour
{
    [field: SerializeField]
    private TMP_Text UsernameTextField { get; set; }

    public string Username { get => UsernameTextField.text; set => UsernameTextField.text = value; }
    public NetworkClientInterface NetworkClientInterface { get; internal set; }

    bool testbool;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    

    public void test() 
    {
        NetworkClientInterface.RPC_ChangeAvatarVoice(!testbool);
    }
}
