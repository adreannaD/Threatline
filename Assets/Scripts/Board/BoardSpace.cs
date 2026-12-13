using UnityEngine;
using UnityEngine.UI;
using System;

public enum BoardPosition
{
    Incoming,
    Danger,
    Defend
}

public class BoardSpace : MonoBehaviour
{
    public int laneNumber;
    public BoardPosition position;

    private Button spaceButton;

    public Action<BoardSpace> onSpaceClicked;

    private void Awake()
    {
        spaceButton = GetComponent<Button>();

        if (spaceButton != null)
        {
            spaceButton.onClick.AddListener(HandleClick);
        }
    }

    private void HandleClick()
    {
        if (onSpaceClicked != null)
        {
            onSpaceClicked(this);
        }
    }
}