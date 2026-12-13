
using System.Collections.Generic;
using UnityEngine;

public class DeckManager : MonoBehaviour
{
    // Decks
    private List<CardData> threatDeck = new List<CardData>();
    private List<CardData> responseDeck = new List<CardData>();
    private List<CardData> specialDeck = new List<CardData>();

    // Discard Piles
    private List<CardData> threatDiscard = new List<CardData>();
    private List<CardData> responseDiscard = new List<CardData>();
    private List<CardData> specialDiscard = new List<CardData>();

    private void Awake()
    {
        InitializeDecks();
    }

    public void InitializeDecks()
    {
        // Clear existing cards
        threatDeck.Clear();
        responseDeck.Clear();
        specialDeck.Clear();

        threatDiscard.Clear();
        responseDiscard.Clear();
        specialDiscard.Clear();

        // Get all nine card definitions
        List<CardData> allCards = CardDatabase.GetAllCardTypes();

        // Create the correct number of copies
        foreach (CardData card in allCards)
        {
            if (card.cardType == CardType.Threat)
            {
                AddCards(threatDeck, card, 8);
            }
            else if (card.cardType == CardType.Response)
            {
                AddCards(responseDeck, card, 8);
            }
            else if (card.cardType == CardType.Special)
            {
                AddCards(specialDeck, card, 2);
            }
        }

        // Shuffle all three decks
        ShuffleDeck(threatDeck);
        ShuffleDeck(responseDeck);
        ShuffleDeck(specialDeck);

        Debug.Log("All decks initialized!");
        Debug.Log("Threat Deck: " + threatDeck.Count);
        Debug.Log("Response Deck: " + responseDeck.Count);
        Debug.Log("Special Deck: " + specialDeck.Count);
    }

    private void AddCards(List<CardData> deck, CardData card, int amount)
    {
        for (int i = 0; i < amount; i++)
        {
            CardData newCard = new CardData
            {
                cardName = card.cardName,
                cardType = card.cardType,
                cardSymbol = card.cardSymbol,
                cardDescription = card.cardDescription,
                cardColor = card.cardColor
            };

            deck.Add(newCard);
        }
    }

    private void ShuffleDeck(List<CardData> deck)
    {
        for (int i = 0; i < deck.Count; i++)
        {
            int randomIndex = Random.Range(i, deck.Count);

            CardData temp = deck[i];
            deck[i] = deck[randomIndex];
            deck[randomIndex] = temp;
        }
    }

    // Draw Cards

    public CardData DrawThreatCard()
    {
        return DrawCard(threatDeck, threatDiscard);
    }

    public CardData DrawResponseCard()
    {
        return DrawCard(responseDeck, responseDiscard);
    }

    public CardData DrawSpecialCard()
    {
        return DrawCard(specialDeck, specialDiscard);
    }

    private CardData DrawCard(
        List<CardData> deck,
        List<CardData> discardPile)
    {
        // Reshuffle the discard pile if the deck is empty
        if (deck.Count == 0 && discardPile.Count > 0)
        {
            deck.AddRange(discardPile);
            discardPile.Clear();

            ShuffleDeck(deck);
        }

        // Return null if there are no cards left
        if (deck.Count == 0)
        {
            return null;
        }

        // Draw the top card
        CardData drawnCard = deck[0];
        deck.RemoveAt(0);

        return drawnCard;
    }

    // Discard Cards

    public void DiscardThreatCard(CardData card)
    {
        threatDiscard.Add(card);
    }

    public void DiscardResponseCard(CardData card)
    {
        responseDiscard.Add(card);
    }

    public void DiscardSpecialCard(CardData card)
    {
        specialDiscard.Add(card);
    }

    // Deck Counts

    public int GetThreatDeckCount()
    {
        return threatDeck.Count;
    }

    public int GetResponseDeckCount()
    {
        return responseDeck.Count;
    }

    public int GetSpecialDeckCount()
    {
        return specialDeck.Count;
    }

    public void DiscardCard(CardData card)
    {
        if (card.cardType == CardType.Threat)
        {
            DiscardThreatCard(card);
        }
        else if (card.cardType == CardType.Response)
        {
            DiscardResponseCard(card);
        }
        else if (card.cardType == CardType.Special)
        {
            DiscardSpecialCard(card);
        }
    }
}
