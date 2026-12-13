using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

public class CardDisplay : MonoBehaviour
{
    public TMP_Text cardNameText;
    public TMP_Text cardSymbolText;
    public TMP_Text cardTypeText;

    public Image cardBackground;
    public Image cardBorder;

    private Button cardButton;
    private Color normalBorderColor;

    private CardData cardData;

    public Action<CardDisplay> onCardClicked;

    private void Awake()
    {
        cardButton = GetComponent<Button>();

        if (cardButton != null)
        {
            cardButton.onClick.AddListener(HandleClick);
        }

        if (cardBorder != null)
        {
            normalBorderColor = cardBorder.color;
        }
    }

    private void HandleClick()
    {
        if (onCardClicked != null)
        {
            onCardClicked(this);
        }
    }

    public void SetCardData(CardData data)
    {
        cardData = data;
        cardNameText.text = data.cardName;
        cardSymbolText.text = data.cardSymbol;
        cardTypeText.text = data.cardType.ToString().ToUpper();

        cardBackground.color = data.cardColor;
    }

    public void SetSelected(bool selected)
    {
        if (cardBorder == null)
        {
            return;
        }

        if (selected)
        {
            cardBorder.color = Color.white;
        }
        else
        {
            cardBorder.color = normalBorderColor;
        }
    }

    public void SetCanSelect(bool canSelect)
    {
        if (cardButton != null)
        {
            cardButton.interactable = canSelect;
        }
    }

    public CardData GetCardData()
    {
        return cardData;
    }
}