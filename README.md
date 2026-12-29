# Laser Gravity

**[Play in your browser / Jouer dans le navigateur (itch.io)](https://mrczor.itch.io/laser-gravity)**

| | |
|---|---|
| ![Start](Screenshots/1-start.jpg) | ![Gameplay](Screenshots/2-play.jpg) |

[English](#english) | [Français](#français)

## English

A 2D reflex game made with Unity for [Kıraathane Game Jam #1](https://itch.io/jam/kiraathane-game-jam-1/rate/2216491). A ball rolls between neon lasers: reverse its gravity to go from the floor to the ceiling, and only touch the lasers of your own colour.

**Development time:** under 48 hours, the time limit of the jam (11-13 August 2023), followed by a few small updates.

### How to play

- **Reverse gravity**: the ball falls towards the other side.
- **Jump**: the ball jumps off the laser it is on.
- Each laser you land on gives one point. Touching the wrong colour or missing the lasers ends the run.
- The ball changes colour every few landings, and the lasers get a little faster each time.

This project uses two on-screen buttons: jump on the left, reverse gravity on the right. In the original jam version, the controls are the space bar and the mouse button.

### Open the project

1. Clone the repository:
   ```
   git clone https://github.com/Mrczor/laser-gravity.git
   ```
2. In Unity Hub, click **Add** and select the folder.
3. Open it with Unity **2021.3.7f1**, the version it was made with. It also runs in Unity 6: if the texts show up as blocks, use **Window > TextMeshPro > Import TMP Essential Resources**.
4. Open `Assets/Scenes/MainMenu.unity` and press **Play**.

### Folders

| Folder | Content |
|---|---|
| `Assets/Scripts` | Game code |
| `Assets/Scenes` | The game scene |
| `Assets/Prefabs` | The two laser types |
| `Packages` | Unity packages used |
| `ProjectSettings` | Project settings |

### Music, images and fonts

The music is not included in this repository, so the game is silent here. Some images and fonts belong to third parties, who keep all their rights. Check their licenses before using them in your own project.

## Français

Un jeu de réflexes 2D réalisé avec Unity pour la [Kıraathane Game Jam #1](https://itch.io/jam/kiraathane-game-jam-1/rate/2216491). Une balle roule entre des lasers néon : inversez sa gravité pour passer du sol au plafond, et ne touchez que les lasers de votre couleur.

**Temps de développement :** moins de 48 heures, la durée de la jam (11-13 août 2023), puis quelques petites mises à jour.

### Comment jouer

- **Inverser la gravité** : la balle tombe de l'autre côté.
- **Sauter** : la balle saute depuis le laser où elle se trouve.
- Chaque laser touché rapporte un point. Toucher la mauvaise couleur ou manquer les lasers met fin à la partie.
- La balle change de couleur toutes les quelques touches, et les lasers accélèrent un peu à chaque fois.

Ce projet utilise deux boutons à l'écran : saut à gauche, gravité à droite. Dans la version d'origine de la game jam, on joue avec la barre d'espace et le bouton de la souris.

### Ouvrir le projet

1. Clonez le dépôt :
   ```
   git clone https://github.com/Mrczor/laser-gravity.git
   ```
2. Dans Unity Hub, cliquez sur **Add** et sélectionnez le dossier.
3. Ouvrez-le avec Unity **2021.3.7f1**, la version utilisée pour le créer. Il fonctionne aussi avec Unity 6 : si les textes s'affichent en blocs, utilisez **Window > TextMeshPro > Import TMP Essential Resources**.
4. Ouvrez `Assets/Scenes/MainMenu.unity` et appuyez sur **Play**.

### Dossiers

| Dossier | Contenu |
|---|---|
| `Assets/Scripts` | Code du jeu |
| `Assets/Scenes` | La scène du jeu |
| `Assets/Prefabs` | Les deux types de lasers |
| `Packages` | Paquets Unity utilisés |
| `ProjectSettings` | Paramètres du projet |

### Musique, images et polices

La musique n'est pas incluse dans ce dépôt, le jeu est donc muet ici. Certaines images et polices appartiennent à des tiers, qui en conservent tous les droits. Vérifiez leurs licences avant de les utiliser dans votre propre projet.
