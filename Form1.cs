using System.Media; // Gestion des fichiers audio (Pour les sons du jeu)

namespace OiseauSauteur
{
    public partial class Form1 : Form
    {
        // *************** VARIABLES DU JEU ***************

        int pipeSpeed = 8; // Vitesse de déplacement horizontale des tuyaux
        int gravity = 15; // Force de la gravité appliquée à l'oiseau
        int score = 0; // Score actuel du joueur
        SoundPlayer jumpSound; // Son joué lors du saut
        SoundPlayer hitSound; // Son joué lors d'une collision
        SoundPlayer pointSound; // Son joué lors d'un gain de point
        bool gameStarted = false; // État de démarrage du jeu

        // *************** INITIALISATION DU JEU ***************
        public Form1()
        {
            // Initialisation des composants visuels
            InitializeComponent();

            // Arrêt initial du timer
            gameTimer.Stop();

            // Configuration initiale des positions
            flappyBird.Top = 100; // Position verticale initiale de l'oiseau
            pipeBottom.Left = 800; // Position initiale du tuyau inférieur
            pipeTop.Left = 950; // Position initiale du tuyau supérieur
            scoreText.Text = "Score : 0"; // Initialisation de l'affichage du score

            // Chargement des ressources audio avec gestion d'erreur
            try
            {
                jumpSound = new SoundPlayer(@"D:\GL L3\C# programming\TP C# LIGL DSCHANG\TP 1 Flappy Bird\flappy-bird-resources\jump.mp3");
                hitSound = new SoundPlayer(@"D:\GL L3\C# programming\TP C# LIGL DSCHANG\TP 1 Flappy Bird\flappy-bird-resources\hit.mp3");
                pointSound = new SoundPlayer(@"D:\GL L3\C# programming\TP C# LIGL DSCHANG\TP 1 Flappy Bird\flappy-bird-resources\point.mp3");
            }
            catch (Exception ex)
            {
                // Affichage d'une erreur si problème de chargement des sons
                MessageBox.Show("Erreur audio : " + ex.Message,
                "Erreur",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            }

            // Affichage des instructions de jeu
            MessageBox.Show("Bienvenue dans Flappy Bird !\n" +
                "ESPACE = Démarrer/SAUTER\n" +
                "Évitez les obstacles !",
                "Instructions",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        // *************** BOUCLE PRINCIPALE ***************
        private void gameTimerEvent(object sender, EventArgs e)
        {
            // Mise à jour de la position verticale de l'oiseau
            flappyBird.Top += gravity;

            // Déplacement des tuyaux vers la gauche
            pipeBottom.Left -= pipeSpeed;
            pipeTop.Left -= pipeSpeed;

            // Affichage du score actualisé
            scoreText.Text = "Score : " + score;

            // Gestion du recyclage des tuyaux
            if (pipeBottom.Left < -150) // Tuyau sorti à gauche
            {
                pipeBottom.Left = 800; // Réapparition à droite
                score++; // Incrémentation du score
                try { pointSound.Play(); } catch { } // Son de point
            }

            if (pipeTop.Left < -180) // Tuyau supérieur sorti
            {
                pipeTop.Left = 950; // Réapparition à droite
                score++; // Incrémentation du score
                try { pointSound.Play(); } catch { } // Son de point
            }

            // Détection des collisions
            if (flappyBird.Bounds.IntersectsWith(pipeBottom.Bounds) || // Collision tuyau bas
                flappyBird.Bounds.IntersectsWith(pipeTop.Bounds) || // Collisiontuyau haut
                flappyBird.Bounds.IntersectsWith(ground.Bounds) || // Collision sol
                flappyBird.Top < -25) // Sortie par le haut
            {
                endGame(); // Déclenchement de la fin de partie
            }
            // Augmentation de la difficulté
            if (score > 5)
            {
                pipeSpeed = 15; // Accélération des tuyaux
            }
        }

        // *************** GESTION DU CLAVIER ***************
        // Événement d'appui sur une touche
        private void gamekeyisdown(object sender, KeyEventArgs e)
        {
            // Vérification de la touche ESPACE
            if (e.KeyCode == Keys.Space)
            {
                // Démarrage du jeu au premier appui
                if (!gameStarted)
                {
                    gameStarted = true; // Marque le jeu comme démarré
                    gameTimer.Start(); // Démarre la boucle principale
                }
                gravity = -15; // Réduction de la gravité pour effet de saut
                               // Lecture du son de saut avec gestion d'erreur
                try { 
                    jumpSound.Play(); 
                } catch { 
                    /* Ignore les erreurs de lecture */ 
                }
            }
        }

        // Événement de relâchement de touche
        private void gamekeyisup(object sender, KeyEventArgs e)
        {
            // Réinitialisation de la gravité quand ESPACE est relâché
            if (e.KeyCode == Keys.Space)
            {
                gravity = 15; // Gravité normale
            }
        }

        // *************** FIN DE PARTIE ***************
        private void endGame()
        {
            gameTimer.Stop(); // Arrêt du déroulement du jeu

            // Lecture du son d'impact
            try { 
                hitSound.Play(); 
            } catch { }

            // Modification de l'affichage du score
            scoreText.Text += " PERDU !";

            // Boîte de dialogue de fin
            DialogResult choice = MessageBox.Show(
                "Score final : " + score + "\nRejouer ?",
                "Partie terminée",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            // Gestion de la réponse
            if (choice == DialogResult.Yes)
                ResetGame(); // Réinitialisation
            else
                this.Close(); // Fermeture
        }

        // *************** RÉINITIALISATION ***************
        private void ResetGame()
        {
            pipeSpeed = 8; // Vitesse initiale
            gravity = 15; // Gravité initiale
            score = 0; // Score remis à zéro
            flappyBird.Top = 100; // Position verticale oiseau
            pipeBottom.Left = 800; // Position tuyau bas
            pipeTop.Left = 950; // Position tuyau haut
            scoreText.Text = "Score : 0"; // Réinitialisation texte
            gameStarted = false; // Statut de jeu
        }
    }
}
