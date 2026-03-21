using TMPro;
using UnityEngine;

public class PlayerNameDisplay : MonoBehaviour
{
    public TMP_Text nameText;

    void Start()
    {
        nameText.text = "Player: " + MainManager.Instance.PlayerName;
    }
}