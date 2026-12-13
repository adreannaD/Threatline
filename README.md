
# Threatline

Threatline is a two-player competitive strategy card game developed in Unity. One player takes the role of the Attacker, attempting to move Threat cards across the board and into the Protected Area. The other player takes the role of the Defender, using Response cards and special abilities to stop incoming threats.

## Game Overview

- **Genre:** Strategy / Card Game
- **Players:** 2 (local multiplayer on the same device)
- **Engine:** Unity 6 LTS
- **Platform:** Windows and WebGL

## Objective

The Attacker wins by successfully moving three Threat cards into the Protected Area.

The Defender wins by preventing the Attacker from reaching that goal before the end of Turn 25.

## Gameplay Features

- Turn-based gameplay with alternating Attacker and Defender actions.
- Three lanes through which Threat cards move toward the Protected Area.
- Three matching Threat and Response pairs:
  - FIRE / WATER
  - BREACH / REINFORCE
  - JAM / REPAIR
- Special cards with unique effects:
  - **JUMP:** Move a Threat forward while skipping a space.
  - **SLIDE:** Move a Threat into an adjacent lane.
  - **DESTROY:** Remove a Response card ahead of a Threat in the same lane.
- Collision mechanics that resolve matching and mismatching Threat and Response cards.
- Card drawing, discard piles, and deck reshuffling.
- Attacker bonus actions and Defender skipped actions following successful defenses.
- In-game Help screen with rules and card references.
- Restart functionality for replaying matches.

## How to Play

1. The Attacker and Defender each begin with three cards.
2. Players alternate turns, with each player taking one action per turn.
3. Available actions include placing a card, moving a card, or drawing a card.
4. The Attacker moves Threat cards forward through the lanes.
5. The Defender positions Response cards to intercept incoming Threats.
6. Matching Threat and Response cards successfully defend against an attack. Mismatched cards do not stop the Threat.
7. The Attacker can use Special cards to create additional strategies.
8. The game ends when the Attacker successfully delivers three Threats or Turn 25 ends.

## Controls

Threatline uses mouse-based controls. Select cards and use the game's interface to perform actions, access the Help screen, and restart the match.

## Running the Project

1. Install Unity 6 LTS through Unity Hub.
2. Clone or download this repository.
3. Open Unity Hub and select **Add Project from Disk**.
4. Select the downloaded `Threatline` project folder.
5. Open the project and load `Assets/Scenes/GameBoard.unity`.
6. Press Play in the Unity Editor to run the game.

## Project Structure

- `Assets/` – Game scripts, scenes, prefabs, and other Unity assets.
- `Packages/` – Unity package dependencies.
- `ProjectSettings/` – Unity project configuration.
- `Builds/` – Local Windows build output (not included in the repository).
- `Web-Build/` – Local WebGL build output (not included in the repository).

## Multiplayer

Threatline currently supports two players sharing the same device. It does not include online multiplayer or computer-controlled opponents.

## Author

Adreanna Danao

Developed as a digital game development project.
