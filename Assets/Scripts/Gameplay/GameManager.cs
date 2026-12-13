using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public DeckManager deckManager;

    public PlayerHand attackerHand;
    public PlayerHand defenderHand;

    public TMP_Text turnIndicator;
    public TMP_Text turnCounter;
    public TMP_Text successfulAttackCounter;
    public TMP_Text gameMessageText;
    public GameObject helpPanel;
    public GameObject restartConfirmationPanel;

    public BoardManager boardManager;

    private bool isAttackerTurn = true;
    private int turnCount = 1;
    private bool gameOver = false;
    private int successfulAttacks = 0;
    private int successfulDefenses = 0;
    private int attackerExtraActions = 0;
    private int defenderSkipActions = 0;
    private bool attackerExtraActionsJustAwarded = false;

    private void Start()
    {
        // Give the Attacker 3 Threat cards
        for (int i = 0; i < 3; i++)
        {
            CardData card = deckManager.DrawThreatCard();
            attackerHand.AddCard(card);
        }

        // Give the Defender 3 Response cards
        for (int i = 0; i < 3; i++)
        {
            CardData card = deckManager.DrawResponseCard();
            defenderHand.AddCard(card);
        }

        // Start with the Attacker's turn
        UpdateTurnDisplay();

        UpdateAttackCounter();
        Debug.Log("Initial player hands have been dealt!");
        ShowGameMessage("The Attacker goes first! Place a Threat to begin.");
    }

    public void EndCurrentTurn()
    {
        if (gameOver)
        {
            return;
        }

        // Handle the Attacker's turn
        if (isAttackerTurn)
        {
            // The action that earned the bonus has just ended
            if (attackerExtraActionsJustAwarded)
            {
                attackerExtraActionsJustAwarded = false;
                UpdateTurnDisplay();
                return;
            }

            // Consume an extra action
            if (attackerExtraActions > 0)
            {
                attackerExtraActions--;

                if (attackerExtraActions > 0)
                {
                    UpdateTurnDisplay();
                    return;
                }
            }

            // Switch to the Defender
            isAttackerTurn = false;

            // Check whether the Defender must skip
            if (defenderSkipActions > 0)
            {
                defenderSkipActions--;

                Debug.Log("Defender's action is skipped!");
                ShowGameMessage("The Defender's action is skipped!");

                CompleteRound();

                if (gameOver)
                {
                    return;
                }
            }
        }
        else
        {
            // Give the Attacker their bonus actions
            if (attackerExtraActions > 0)
            {
                isAttackerTurn = true;
                UpdateTurnDisplay();
                return;
            }

            // Complete the round normally
            CompleteRound();

            if (gameOver)
            {
                return;
            }
        }

        UpdateTurnDisplay();
    }

    private void CompleteRound()
    {
        if (turnCount >= 25)
        {
            Debug.Log("Turn 25 completed!");

            if (successfulAttacks < 3)
            {
                EndGame(false);
            }
            else
            {
                EndGame(true);
            }

            return;
        }

        turnCount++;
        isAttackerTurn = true;
    }

    private void UpdateTurnDisplay()
    {
        if (isAttackerTurn)
        {
            turnIndicator.text = "ATTACKER'S TURN";
        }
        else
        {
            turnIndicator.text = "DEFENDER'S TURN";
        }

        turnCounter.text = "TURN " + turnCount + " / 25";

        attackerHand.SetCanSelectCards(isAttackerTurn);
        defenderHand.SetCanSelectCards(!isAttackerTurn);
    }

    public void TryPlaceSelectedCard(BoardSpace space)
    {
        if (gameOver)
        {
            return;
        }
        // Get the hand belonging to the current player
        PlayerHand currentHand;

        if (isAttackerTurn)
        {
            currentHand = attackerHand;
        }
        else
        {
            currentHand = defenderHand;
        }

        // Get the selected card
        CardData selectedCard = currentHand.GetSelectedCard();

        if (selectedCard == null)
        {
            Debug.Log("Select a card first!");
            return;
        }

        if (selectedCard.cardType == CardType.Special)
        {
            Debug.Log("Special cards must be used with their special action.");
            return;
        }

        // Attempt to place the card
        string message;

        bool success = boardManager.TryPlaceCard(
            space,
            selectedCard,
            out message
        );

        Debug.Log(message);
        ShowGameMessage(message);

        if (success)
        {
            // Remove the card from the player's hand
            currentHand.RemoveCard(selectedCard);

            // The player's action is complete
            EndCurrentTurn();
        }
    }

    public bool IsAttackerTurn()
    {
        return isAttackerTurn;
    }

    public int GetSuccessfulAttacks()
    {
        return successfulAttacks;
    }

    public void AddSuccessfulAttack()
    {
        successfulAttacks++;
        UpdateAttackCounter();

        Debug.Log("Successful attacks: " + successfulAttacks);

        if (successfulAttacks >= 3)
        {
            EndGame(true);
        }
    }
    private void UpdateAttackCounter()
    {
        successfulAttackCounter.text =
            "SUCCESSFUL ATTACKS: " + successfulAttacks + " / 3";
    }

    public void ShowGameMessage(string message)
    {
        if (gameMessageText != null)
        {
            gameMessageText.text = message;
        }
    }

    private void EndGame(bool attackerWon)
    {
        gameOver = true;

        if (attackerWon)
        {
            turnIndicator.text = "ATTACKER WINS!";
            ShowGameMessage("GAME OVER! The Attacker successfully breached the Protected Area!");
        }
        else
        {
            turnIndicator.text = "DEFENDER WINS!";
            ShowGameMessage("GAME OVER! The Defender successfully protected the area!");
        }

        attackerHand.SetCanSelectCards(false);
        defenderHand.SetCanSelectCards(false);

        Debug.Log(attackerWon
            ? "Attacker wins!"
            : "Defender wins!");
    }

    public int GetSuccessfulDefenses()
    {
        return successfulDefenses;
    }

    public void AddSuccessfulDefense()
    {
        successfulDefenses++;
        defenderSkipActions++;
    }

    public void GiveAttackerExtraActions(int amount)
    {
        attackerExtraActions += amount;

        // Don't count the current Attacker action as a bonus action
        if (isAttackerTurn)
        {
            attackerExtraActionsJustAwarded = true;
        }

        ShowGameMessage("The Attacker earned " + amount + " bonus action(s)!");
    }

    public void DrawCard()
    {
        if (gameOver)
        {
            return;
        }

        if (isAttackerTurn)
        {
            int threatCount = boardManager.GetThreatCountOnBoard();

            CardData drawnCard = null;

            // Three Threats on the board: draw a Special card.
            if (threatCount == 3)
            {
                if (attackerHand.HasSpecialCard())
                {
                    Debug.Log("You already have a Special card!");
                    ShowGameMessage("You already have a Special card!");
                    return;
                }

                drawnCard = deckManager.DrawSpecialCard();

                if (drawnCard == null)
                {
                    Debug.Log("No Special cards available to draw!");
                    ShowGameMessage("No Special cards available to draw!");
                    return;
                }

                Debug.Log("Attacker drew Special card: " + drawnCard.cardName + ".");
                ShowGameMessage("Attacker drew Special card: " + drawnCard.cardName + ".");
            }
            // Fewer than three Threats: draw a Threat card.
            else if (threatCount < 3)
            {
                drawnCard = deckManager.DrawThreatCard();

                if (drawnCard == null)
                {
                    Debug.Log("No Threat cards available to draw!");
                    ShowGameMessage("No Threat cards available to draw!");
                    return;
                }

                Debug.Log("Attacker drew " + drawnCard.cardName + ".");
                ShowGameMessage("Attacker drew " + drawnCard.cardName + ".");
            }
            else
            {
                Debug.Log("Cannot draw another card!");
                ShowGameMessage("Cannot draw another card!");
                return;
            }

            attackerHand.AddCard(drawnCard);
        }
        else
        {
            // Defender's five-card hand limit.
            if (defenderHand.GetHandSize() >= 5)
            {
                Debug.Log("The Defender's hand is full!");
                ShowGameMessage("The Defender's hand is full!");
                return;
            }

            CardData drawnCard = deckManager.DrawResponseCard();

            if (drawnCard == null)
            {
                Debug.Log("No Response cards available to draw!");
                ShowGameMessage("No Response cards available to draw!");
                return;
            }

            defenderHand.AddCard(drawnCard);

            Debug.Log("Defender drew " + drawnCard.cardName + ".");
            ShowGameMessage("Defender drew " + drawnCard.cardName + ".");
        }

        // Drawing consumes the player's action.
        EndCurrentTurn();
    }

    public CardData GetSelectedSpecialCard()
    {
        if (!isAttackerTurn)
        {
            return null;
        }

        CardData selectedCard = attackerHand.GetSelectedCard();

        if (selectedCard != null &&
            selectedCard.cardType == CardType.Special)
        {
            return selectedCard;
        }

        return null;
    }

    public void OpenHelp()
    {
        helpPanel.SetActive(true);
    }

    public void CloseHelp()
    {
        helpPanel.SetActive(false);
    }

    public void OpenRestartConfirmation()
    {
        restartConfirmationPanel.SetActive(true);
    }

    public void CloseRestartConfirmation()
    {
        restartConfirmationPanel.SetActive(false);
    }

    public void RestartGame()
    {
        // Reset game variables.
        isAttackerTurn = true;
        turnCount = 1;
        gameOver = false;

        successfulAttacks = 0;
        successfulDefenses = 0;

        attackerExtraActions = 0;
        defenderSkipActions = 0;
        attackerExtraActionsJustAwarded = false;

        // Clear both players' hands.
        attackerHand.ClearHand();
        defenderHand.ClearHand();

        // Clear all cards from the board.
        boardManager.ClearBoard();

        // Reinitialize and shuffle all decks.
        deckManager.InitializeDecks();

        // Deal three new Threat cards.
        for (int i = 0; i < 3; i++)
        {
            CardData card = deckManager.DrawThreatCard();
            attackerHand.AddCard(card);
        }

        // Deal three new Response cards.
        for (int i = 0; i < 3; i++)
        {
            CardData card = deckManager.DrawResponseCard();
            defenderHand.AddCard(card);
        }

        // Update the interface.
        UpdateTurnDisplay();
        UpdateAttackCounter();

        restartConfirmationPanel.SetActive(false);

        ShowGameMessage("New game started! The Attacker goes first.");

        Debug.Log("Game successfully restarted!");
    }

    public bool IsGameOver()
    {
        return gameOver;
    }
}