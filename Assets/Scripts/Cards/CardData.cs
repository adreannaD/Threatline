using UnityEngine;

public enum CardType
{
    Threat,
    Response,
    Special
}

[System.Serializable]
public class CardData
{
    public string cardName;
    public CardType cardType;
    public string cardSymbol;
    public string cardDescription;
    public Color cardColor;
}