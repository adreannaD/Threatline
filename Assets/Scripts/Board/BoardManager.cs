using System.Collections.Generic;
using UnityEngine;

public class BoardManager : MonoBehaviour
{
    public BoardSpace[] boardSpaces;
    public GameObject cardPrefab;
    public GameManager gameManager;
    public DeckManager deckManager;

    private Dictionary<BoardSpace, CardData> occupiedSpaces =
        new Dictionary<BoardSpace, CardData>();
    private CardDisplay selectedBoardCard;
    private CardData selectedBoardCardData;

    private void Start()
    {
        // Connect every board space to the BoardManager
        foreach (BoardSpace space in boardSpaces)
        {
            space.onSpaceClicked = OnBoardSpaceClicked;
        }
    }

    private void OnBoardSpaceClicked(BoardSpace space)
    {
        // Check whether a board card is selected
        if (selectedBoardCardData != null)
        {
            string message;
            bool success;

            // Move the selected card based on its type
            if (selectedBoardCardData.cardType == CardType.Threat)
            {
                success = TryMoveThreat(
                    space,
                    selectedBoardCardData,
                    out message
                );
            }
            else
            {
                success = TryMoveResponse(
                    space,
                    selectedBoardCardData,
                    out message
                );
            }

            Debug.Log(message);
            gameManager.ShowGameMessage(message);

            if (success)
            {
                selectedBoardCard = null;
                selectedBoardCardData = null;
                gameManager.EndCurrentTurn();
            }

            return;
        }

        // Otherwise, try placing a card from the player's hand
        gameManager.TryPlaceSelectedCard(space);
    }

    public bool TryPlaceCard(
    BoardSpace space,
    CardData card,
    out string message)
    {
        // Threats can only be placed in INCOMING.
        if (card.cardType == CardType.Threat &&
            space.position != BoardPosition.Incoming)
        {
            message = "Threat cards must be placed in INCOMING.";
            return false;
        }

        // Responses can only be placed in DEFEND.
        if (card.cardType == CardType.Response &&
            space.position != BoardPosition.Defend)
        {
            message = "Response cards must be placed in DEFEND.";
            return false;
        }

        if (card.cardType == CardType.Special)
        {
            message = "Special cards cannot be placed directly.";
            return false;
        }

        // Check whether the destination is occupied.
        if (occupiedSpaces.ContainsKey(space))
        {
            CardData existingCard = occupiedSpaces[space];

            // Allow a Response to collide with a Threat.
            if (card.cardType == CardType.Response &&
                existingCard.cardType == CardType.Threat)
            {
                bool successfulDefense =
                    AreMatchingCards(existingCard, card);

                if (successfulDefense)
                {
                    RemoveCardFromBoard(space, existingCard);

                    deckManager.DiscardCard(existingCard);
                    deckManager.DiscardCard(card);

                    gameManager.AddSuccessfulDefense();
                    gameManager.GiveAttackerExtraActions(1);

                    message = "Successful defense! Both cards were discarded.";
                }
                else
                {
                    deckManager.DiscardCard(card);

                    message = "Mismatch! The Response was discarded.";
                }

                return true;
            }

            message = "That space is already occupied!";
            return false;
        }

        // Only one Threat can occupy each lane.
        if (card.cardType == CardType.Threat)
        {
            foreach (KeyValuePair<BoardSpace, CardData> entry in occupiedSpaces)
            {
                if (entry.Value.cardType == CardType.Threat &&
                    entry.Key.laneNumber == space.laneNumber)
                {
                    message = "This lane already has a Threat!";
                    return false;
                }
            }
        }

        // Place the card normally.
        occupiedSpaces.Add(space, card);

        GameObject newCard = Instantiate(cardPrefab, space.transform);

        RectTransform cardRect =
            newCard.GetComponent<RectTransform>();

        cardRect.anchoredPosition = Vector2.zero;

        CardDisplay display = newCard.GetComponent<CardDisplay>();
        display.SetCardData(card);
        display.onCardClicked = OnBoardCardClicked;

        CanvasGroup canvasGroup = newCard.AddComponent<CanvasGroup>();
        canvasGroup.blocksRaycasts = true;

        message = "Card placed successfully!";
        return true;
    }

    public bool TryMoveThreat(
    BoardSpace destination,
    CardData card,
    out string message)
    {
        if (!gameManager.IsAttackerTurn())
        {
            message = "Only the Attacker can move Threat cards.";
            return false;
        }

        // Find where this Threat is currently located.
        BoardSpace currentSpace = GetCardSpace(card);

        if (currentSpace == null)
        {
            message = "That Threat is not on the board.";
            return false;
        }

        CardData specialCard = gameManager.GetSelectedSpecialCard();

        if (specialCard != null)
        {
            if (specialCard.cardName == "JUMP")
            {
                return TryJumpThreat(
                    destination,
                    card,
                    currentSpace,
                    specialCard,
                    out message
                );
            }

            if (specialCard.cardName == "SLIDE")
            {
                return TrySlideThreat(
                    destination,
                    card,
                    currentSpace,
                    specialCard,
                    out message
                );
            }

            if (specialCard.cardName == "DESTROY")
            {
                return TryDestroyResponse(
                    destination,
                    card,
                    currentSpace,
                    specialCard,
                    out message
                );
            }
        }

        // Check whether the destination is a Protected Area slot.
        bool movingToProtectedArea = destination.laneNumber == 0;

        // Normal movement must stay in the same lane.
        if (!movingToProtectedArea &&
            destination.laneNumber != currentSpace.laneNumber)
        {
            message = "Threats cannot change lanes through normal movement.";
            return false;
        }

        // Normal movement must advance exactly one position.
        if (!movingToProtectedArea &&
            (int)destination.position != (int)currentSpace.position + 1)
        {
            message = "Threats can only move one space forward.";
            return false;
        }

        // Threats must reach DEFEND before entering the Protected Area.
        if (movingToProtectedArea &&
            currentSpace.position != BoardPosition.Defend)
        {
            message = "Threats must reach DEFEND before entering the Protected Area.";
            return false;
        }

        // Check whether the destination is occupied.
        if (occupiedSpaces.ContainsKey(destination))
        {
            string collisionMessage;

            if (!CheckCollision(destination, card, out collisionMessage))
            {
                message = collisionMessage;
                return false;
            }

            CardData existingCard = occupiedSpaces[destination];

            bool moveCard;

            ResolveCollision(
                currentSpace,
                destination,
                card,
                existingCard,
                out moveCard,
                out message
            );

            if (!moveCard)
            {
                return true;
            }
        }

        // Move the card in the board's records.
        occupiedSpaces.Remove(currentSpace);
        occupiedSpaces.Add(destination, card);

        // Count a successful attack when a Threat reaches the Protected Area.
        if (movingToProtectedArea)
        {
            gameManager.AddSuccessfulAttack();

            // Stop if the Attacker has won.
            if (gameManager.IsGameOver())
            {
                message = "GAME OVER! The Attacker successfully breached the Protected Area!";
                return true;
            }
        }

        // Move the card's visual object.
        Transform cardVisual = selectedBoardCard.transform;

        cardVisual.SetParent(destination.transform);

        RectTransform cardRect =
            cardVisual.GetComponent<RectTransform>();

        cardRect.anchoredPosition = Vector2.zero;

        cardVisual.GetComponent<CardDisplay>().SetSelected(false);

        message = movingToProtectedArea
            ? "Threat successfully reached the Protected Area!"
            : "Threat moved successfully!";

        return true;
    }

    private bool TryJumpThreat(
    BoardSpace destination,
    CardData card,
    BoardSpace currentSpace,
    CardData specialCard,
    out string message)
    {
        // JUMP skips one space forward.
        bool validDestination = false;

        if (currentSpace.position == BoardPosition.Incoming)
        {
            validDestination =
                destination.laneNumber == currentSpace.laneNumber &&
                destination.position == BoardPosition.Defend;
        }
        else if (currentSpace.position == BoardPosition.Danger)
        {
            validDestination = destination.laneNumber == 0;
        }

        if (!validDestination)
        {
            message = "That is not a valid JUMP destination!";
            return false;
        }

        // Check for a collision at the destination.
        bool collided = occupiedSpaces.ContainsKey(destination);

        if (collided)
        {
            string collisionMessage;

            if (!CheckCollision(destination, card, out collisionMessage))
            {
                message = collisionMessage;
                return false;
            }

            CardData existingCard = occupiedSpaces[destination];

            bool moveCard;

            ResolveCollision(
                currentSpace,
                destination,
                card,
                existingCard,
                out moveCard,
                out message
            );

            if (!moveCard)
            {
                // Both cards were discarded in a successful defense.
                gameManager.attackerHand.RemoveCard(specialCard);
                deckManager.DiscardCard(specialCard);

                return true;
            }
        }

        // Move the Threat.
        occupiedSpaces.Remove(currentSpace);
        occupiedSpaces.Add(destination, card);

        Transform cardVisual = selectedBoardCard.transform;
        cardVisual.SetParent(destination.transform);

        RectTransform cardRect =
            cardVisual.GetComponent<RectTransform>();

        cardRect.anchoredPosition = Vector2.zero;

        cardVisual.GetComponent<CardDisplay>().SetSelected(false);

        // Count a successful attack if the Threat reaches the Protected Area.
        if (destination.laneNumber == 0)
        {
            gameManager.AddSuccessfulAttack();
        }

        // Discard the JUMP card.
        gameManager.attackerHand.RemoveCard(specialCard);
        deckManager.DiscardCard(specialCard);

        // Stop if the Attacker has won.
        if (gameManager.IsGameOver())
        {
            message = "GAME OVER! The Attacker successfully breached the Protected Area!";
            return true;
        }

        if (collided)
        {
            message = "Mismatch! Response discarded. Threat used JUMP successfully.";
        }
        else
        {
            message = destination.laneNumber == 0
                ? "Threat used JUMP and reached the Protected Area!"
                : "Threat used JUMP successfully!";
        }

        return true;
    }

    private bool TrySlideThreat(
    BoardSpace destination,
    CardData card,
    BoardSpace currentSpace,
    CardData specialCard,
    out string message)
    {
        // SLIDE can only move between adjacent lanes.
        bool adjacentLane =
            Mathf.Abs(destination.laneNumber - currentSpace.laneNumber) == 1;

        if (!adjacentLane ||
            destination.position != currentSpace.position ||
            destination.laneNumber == 0)
        {
            message = "That is not a valid SLIDE destination!";
            return false;
        }

        // Check whether the destination lane already contains another Threat.
        foreach (KeyValuePair<BoardSpace, CardData> entry in occupiedSpaces)
        {
            if (entry.Value.cardType == CardType.Threat &&
                entry.Key.laneNumber == destination.laneNumber)
            {
                message = "The destination lane already has a Threat!";
                return false;
            }
        }

        // Check for a collision with a Response.
        if (occupiedSpaces.ContainsKey(destination))
        {
            string collisionMessage;

            if (!CheckCollision(destination, card, out collisionMessage))
            {
                message = collisionMessage;
                return false;
            }

            CardData existingCard = occupiedSpaces[destination];

            bool moveCard;

            ResolveCollision(
                currentSpace,
                destination,
                card,
                existingCard,
                out moveCard,
                out message
            );

            // Both cards were discarded after a successful defense.
            if (!moveCard)
            {
                gameManager.attackerHand.RemoveCard(specialCard);
                deckManager.DiscardCard(specialCard);

                return true;
            }
        }

        // Move the Threat to the adjacent lane.
        occupiedSpaces.Remove(currentSpace);
        occupiedSpaces.Add(destination, card);

        Transform cardVisual = selectedBoardCard.transform;
        cardVisual.SetParent(destination.transform);

        RectTransform cardRect =
            cardVisual.GetComponent<RectTransform>();

        cardRect.anchoredPosition = Vector2.zero;

        cardVisual.GetComponent<CardDisplay>().SetSelected(false);

        // Discard the SLIDE card.
        gameManager.attackerHand.RemoveCard(specialCard);
        deckManager.DiscardCard(specialCard);

        message = "Threat used SLIDE successfully!";
        return true;
    }

    private bool TryDestroyResponse(
    BoardSpace destination,
    CardData card,
    BoardSpace currentSpace,
    CardData specialCard,
    out string message)
    {
        // The Response must be in the same lane as the selected Threat.
        if (destination.laneNumber != currentSpace.laneNumber)
        {
            message = "The Response must be in the same lane as the Threat!";
            return false;
        }

        // The Response must be farther ahead than the Threat.
        if ((int)destination.position <= (int)currentSpace.position)
        {
            message = "The Response must be in front of the Threat!";
            return false;
        }

        // Make sure a Response actually occupies the destination.
        if (!occupiedSpaces.ContainsKey(destination) ||
            occupiedSpaces[destination].cardType != CardType.Response)
        {
            message = "Select a Response card to destroy!";
            return false;
        }

        CardData response = occupiedSpaces[destination];

        // Remove the Response from the board and discard it.
        RemoveCardFromBoard(destination, response);
        deckManager.DiscardCard(response);

        // Discard the DESTROY card.
        gameManager.attackerHand.RemoveCard(specialCard);
        deckManager.DiscardCard(specialCard);

        message = "DESTROY successful! The Response was discarded.";
        return true;
    }

    private bool CheckCollision(
    BoardSpace destination,
    CardData movingCard,
    out string message)
    {
        // Check whether another card occupies the destination
        if (!occupiedSpaces.ContainsKey(destination))
        {
            message = "";
            return false;
        }

        CardData existingCard = occupiedSpaces[destination];

        // Check whether the two cards are different types
        bool isCollision =
            (movingCard.cardType == CardType.Threat &&
             existingCard.cardType == CardType.Response) ||
            (movingCard.cardType == CardType.Response &&
             existingCard.cardType == CardType.Threat);

        if (!isCollision)
        {
            message = "That space is occupied!";
            return false;
        }

        message = "Collision detected!";
        return true;
    }

    private bool AreMatchingCards(CardData threat, CardData response)
    {
        if (threat.cardName == "FIRE" &&
            response.cardName == "WATER")
        {
            return true;
        }

        if (threat.cardName == "BREACH" &&
            response.cardName == "REINFORCE")
        {
            return true;
        }

        if (threat.cardName == "JAM" &&
            response.cardName == "REPAIR")
        {
            return true;
        }

        return false;
    }

    private void RemoveCardFromBoard(BoardSpace space, CardData card)
    {
        // Remove the card from the board records
        if (occupiedSpaces.ContainsKey(space) &&
            occupiedSpaces[space] == card)
        {
            occupiedSpaces.Remove(space);
        }

        // Find and remove the card's visual object
        foreach (Transform child in space.transform)
        {
            CardDisplay display = child.GetComponent<CardDisplay>();

            if (display != null &&
                display.GetCardData() == card)
            {
                Destroy(child.gameObject);
                break;
            }
        }
    }

    private void ResolveCollision(
        BoardSpace currentSpace,
        BoardSpace destination,
        CardData movingCard,
        CardData existingCard,
        out bool moveCard,
        out string message)
    {
        // Identify the Threat and Response
        CardData threat;
        CardData response;

        if (movingCard.cardType == CardType.Threat)
        {
            threat = movingCard;
            response = existingCard;
        }
        else
        {
            threat = existingCard;
            response = movingCard;
        }

        // Check whether the cards match
        bool successfulDefense = AreMatchingCards(threat, response);

        if (successfulDefense)
        {
            // Discard both cards
            RemoveCardFromBoard(currentSpace, movingCard);
            RemoveCardFromBoard(destination, existingCard);

            deckManager.DiscardCard(threat);
            deckManager.DiscardCard(response);

            gameManager.AddSuccessfulDefense();
            gameManager.GiveAttackerExtraActions(1);

            moveCard = false;
            message = "Successful defense! Both cards were discarded.";
            return;
        }

        // Mismatched cards: discard only the Response
        RemoveCardFromBoard(
            movingCard.cardType == CardType.Response
                ? currentSpace
                : destination,
            response
        );

        deckManager.DiscardCard(response);

        // A surviving Threat moves into the cleared space
        moveCard = movingCard.cardType == CardType.Threat;

        message = "Mismatch! The Response was discarded.";
    }

    public bool TryMoveResponse(
    BoardSpace destination,
    CardData card,
    out string message)
    {
        if (gameManager.IsAttackerTurn())
        {
            message = "Only the Defender can move Response cards.";
            return false;
        }

        BoardSpace currentSpace = GetCardSpace(card);

        if (currentSpace == null)
        {
            message = "That Response card is not on the board.";
            return false;
        }

        if (destination.laneNumber != currentSpace.laneNumber)
        {
            message = "Response cards cannot change lanes.";
            return false;
        }

        bool movingToDanger =
            currentSpace.position == BoardPosition.Defend &&
            destination.position == BoardPosition.Danger;

        bool movingToIncoming =
            currentSpace.position == BoardPosition.Danger &&
            destination.position == BoardPosition.Incoming;

        if (!movingToDanger && !movingToIncoming)
        {
            message = "That is not a valid Response movement.";
            return false;
        }

        if (movingToIncoming)
        {
            if (!occupiedSpaces.ContainsKey(destination) ||
                occupiedSpaces[destination].cardType != CardType.Threat)
            {
                message = "A Threat must occupy INCOMING before a Response can move there.";
                return false;
            }
        }

        // Check whether the destination contains a Threat.
        if (occupiedSpaces.ContainsKey(destination))
        {
            string collisionMessage;

            if (!CheckCollision(destination, card, out collisionMessage))
            {
                message = collisionMessage;
                return false;
            }

            CardData existingCard = occupiedSpaces[destination];

            bool moveCard;

            ResolveCollision(
                currentSpace,
                destination,
                card,
                existingCard,
                out moveCard,
                out message
            );

            return true;
        }

        // Normal movement when the destination is empty.
        occupiedSpaces.Remove(currentSpace);
        occupiedSpaces.Add(destination, card);

        Transform cardVisual = selectedBoardCard.transform;
        cardVisual.SetParent(destination.transform);

        RectTransform cardRect =
            cardVisual.GetComponent<RectTransform>();

        cardRect.anchoredPosition = Vector2.zero;

        cardVisual.GetComponent<CardDisplay>().SetSelected(false);

        message = "Response moved successfully!";
        return true;
    }

    public BoardSpace GetCardSpace(CardData card)
    {
        foreach (KeyValuePair<BoardSpace, CardData> entry in occupiedSpaces)
        {
            if (entry.Value == card)
            {
                return entry.Key;
            }
        }

        return null;
    }

    private void OnBoardCardClicked(CardDisplay clickedCard)
    {
        // If we already selected a board card, clicking another
        // board card means we want to move into its space.
        if (selectedBoardCardData != null &&
            clickedCard != selectedBoardCard)
        {
            BoardSpace destination =
                clickedCard.GetComponentInParent<BoardSpace>();

            if (destination == null)
            {
                return;
            }

            string message;
            bool success;

            if (selectedBoardCardData.cardType == CardType.Threat)
            {
                success = TryMoveThreat(
                    destination,
                    selectedBoardCardData,
                    out message
                );
            }
            else
            {
                success = TryMoveResponse(
                    destination,
                    selectedBoardCardData,
                    out message
                );
            }

            Debug.Log(message);
            gameManager.ShowGameMessage(message);

            if (success)
            {
                selectedBoardCard = null;
                selectedBoardCardData = null;
                gameManager.EndCurrentTurn();
            }

            return;
        }

        CardData specialCard = gameManager.GetSelectedSpecialCard();

        if (specialCard != null)
        {
            // DESTROY: Select a Threat first, then select a Response.
            if (specialCard.cardName == "DESTROY" &&
                selectedBoardCardData != null &&
                clickedCard.GetCardData().cardType == CardType.Response)
            {
                BoardSpace destination =
                    clickedCard.GetComponentInParent<BoardSpace>();

                if (destination == null)
                {
                    return;
                }

                string message;

                bool success = TryMoveThreat(
                    destination,
                    selectedBoardCardData,
                    out message
                );

                Debug.Log(message);
                gameManager.ShowGameMessage(message);

                if (success)
                {
                    selectedBoardCard = null;
                    selectedBoardCardData = null;

                    gameManager.EndCurrentTurn();
                }

                return;
            }

            // JUMP and SLIDE: Select a Threat as the target.
            if (clickedCard.GetCardData().cardType == CardType.Threat)
            {
                if (selectedBoardCard != null)
                {
                    selectedBoardCard.SetSelected(false);
                }

                selectedBoardCard = clickedCard;
                selectedBoardCardData = clickedCard.GetCardData();

                selectedBoardCard.SetSelected(true);
            }
            else
            {
                Debug.Log("Select a Threat to use the Special card.");
            }

            return;
        }

        CardData card = clickedCard.GetCardData();

        if (gameManager.IsAttackerTurn())
        {
            if (card.cardType != CardType.Threat)
            {
                return;
            }
        }
        else
        {
            if (card.cardType != CardType.Response)
            {
                return;
            }
        }

        if (selectedBoardCard == clickedCard)
        {
            selectedBoardCard.SetSelected(false);
            selectedBoardCard = null;
            selectedBoardCardData = null;
            return;
        }

        if (selectedBoardCard != null)
        {
            selectedBoardCard.SetSelected(false);
        }

        selectedBoardCard = clickedCard;
        selectedBoardCardData = card;
        selectedBoardCard.SetSelected(true);
    }

    public int GetThreatCountOnBoard()
    {
        int count = 0;

        foreach (KeyValuePair<BoardSpace, CardData> entry in occupiedSpaces)
        {
            if (entry.Value.cardType == CardType.Threat)
            {
                count++;
            }
        }

        return count;
    }

    public void ClearBoard()
    {
        foreach (BoardSpace space in boardSpaces)
        {
            foreach (Transform child in space.transform)
            {
                CardDisplay display = child.GetComponent<CardDisplay>();

                if (display != null)
                {
                    Destroy(child.gameObject);
                }
            }
        }

        occupiedSpaces.Clear();

        selectedBoardCard = null;
        selectedBoardCardData = null;
    }
}