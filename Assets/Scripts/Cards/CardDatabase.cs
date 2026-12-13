
using System.Collections.Generic;
using UnityEngine;

public static class CardDatabase
{
    public static List<CardData> GetAllCardTypes()
    {
        List<CardData> cards = new List<CardData>();

        // Card Colors
        Color threatColor = new Color32(255, 139, 212, 255);   // #FF8BD4
        Color responseColor = new Color32(121, 255, 137, 255); // #79FF89
        Color specialColor = new Color32(255, 250, 129, 255);  // #FFFA81

        // Threat Cards
        cards.Add(new CardData
        {
            cardName = "FIRE",
            cardType = CardType.Threat,
            cardSymbol = "F",
            cardDescription = "Countered by WATER.",
            cardColor = threatColor
        });

        cards.Add(new CardData
        {
            cardName = "BREACH",
            cardType = CardType.Threat,
            cardSymbol = "B",
            cardDescription = "Countered by REINFORCE.",
            cardColor = threatColor
        });

        cards.Add(new CardData
        {
            cardName = "JAM",
            cardType = CardType.Threat,
            cardSymbol = "J",
            cardDescription = "Countered by REPAIR.",
            cardColor = threatColor
        });

        // Response Cards
        cards.Add(new CardData
        {
            cardName = "WATER",
            cardType = CardType.Response,
            cardSymbol = "W",
            cardDescription = "Counters FIRE.",
            cardColor = responseColor
        });

        cards.Add(new CardData
        {
            cardName = "REINFORCE",
            cardType = CardType.Response,
            cardSymbol = "R",
            cardDescription = "Counters BREACH.",
            cardColor = responseColor
        });

        cards.Add(new CardData
        {
            cardName = "REPAIR",
            cardType = CardType.Response,
            cardSymbol = "R",
            cardDescription = "Counters JAM.",
            cardColor = responseColor
        });

        // Special Cards
        cards.Add(new CardData
        {
            cardName = "JUMP",
            cardType = CardType.Special,
            cardSymbol = "J",
            cardDescription = "Move a Threat forward, skipping the next space.",
            cardColor = specialColor
        });

        cards.Add(new CardData
        {
            cardName = "SLIDE",
            cardType = CardType.Special,
            cardSymbol = "S",
            cardDescription = "Move a Threat into an adjacent lane.",
            cardColor = specialColor
        });

        cards.Add(new CardData
        {
            cardName = "DESTROY",
            cardType = CardType.Special,
            cardSymbol = "D",
            cardDescription = "Discard a Response card in front of the Attacker.",
            cardColor = specialColor
        });

        return cards;
    }
}
