using System.Collections.Generic;
using UnityEngine;

public class PlayerHand : MonoBehaviour
{
    public List<CardData> cards = new List<CardData>();

    public Transform handContainer;
    public GameObject cardPrefab;

    private CardDisplay selectedCard;

    private bool canSelectCards = false;

    public void AddCard(CardData card)
    {
        if (card == null)
        {
            return;
        }

        cards.Add(card);

        UpdateHandDisplay();
    }

    public void RemoveCard(CardData card)
    {
        if (cards.Contains(card))
        {
            cards.Remove(card);

            UpdateHandDisplay();
        }
    }

    public void ClearHand()
    {
        cards.Clear();
        UpdateHandDisplay();
    }

    public void UpdateHandDisplay()
    {
        // Clear the current selection
        selectedCard = null;

        // Remove existing displayed cards
        foreach (Transform child in handContainer)
        {
            Destroy(child.gameObject);
        }

        // Create a visual card for each card in the hand
        foreach (CardData card in cards)
        {
            GameObject newCard = Instantiate(cardPrefab, handContainer);

            CardDisplay display = newCard.GetComponent<CardDisplay>();

            display.SetCardData(card);

            // Tell this hand when one of its cards is clicked
            display.onCardClicked = OnCardClicked;
            display.SetCanSelect(canSelectCards);
        }
    }

    private void OnCardClicked(CardDisplay clickedCard)
    {
        if (selectedCard == clickedCard)
        {
            selectedCard.SetSelected(false);
            selectedCard = null;
            return;
        }

        if (selectedCard != null)
        {
            selectedCard.SetSelected(false);
        }

        selectedCard = clickedCard;
        selectedCard.SetSelected(true);
    }

    public int GetHandSize()
    {
        return cards.Count;
    }

    public void SetCanSelectCards(bool canSelect)
    {
        canSelectCards = canSelect;

        foreach (Transform child in handContainer)
        {
            CardDisplay display = child.GetComponent<CardDisplay>();

            if (display != null)
            {
                display.SetCanSelect(canSelectCards);

                if (!canSelectCards)
                {
                    display.SetSelected(false);
                }
            }
        }

        if (!canSelectCards)
        {
            selectedCard = null;
        }
    }

    public CardData GetSelectedCard()
    {
        if (selectedCard == null)
        {
            return null;
        }

        return selectedCard.GetCardData();
    }

    public bool HasSpecialCard()
    {
        foreach (CardData card in cards)
        {
            if (card.cardType == CardType.Special)
            {
                return true;
            }
        }

        return false;
    }
}