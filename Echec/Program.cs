using System;
using System.Collections.Generic;

namespace JeuEchecs
{
    // ============================
    // Classe Case
    // ============================
    public class Case
    {
        public char Couleur { get; set; } // B = blanc, N = noir
        public int Rangee { get; set; }   // 1..8
        public char Colonne { get; set; } // a..h

        public Piece? Piece { get; set; }

        public Case(char couleur, int rangee, char colonne)
        {
            Couleur = couleur;
            Rangee = rangee;
            Colonne = colonne;
        }
    }

    // ============================
    // Classe Echiquier
    // ============================
    public class Echiquier
    {
        public int Taille { get; set; } = 8;
        public List<Case> Cases { get; set; }

        public Echiquier()
        {
            Cases = new List<Case>();
            // On crée les 64 cases
            for (int i = 1; i <= 8; i++)
            {
                for (char j = 'a'; j <= 'h'; j++)
                {
                    char couleur = ((i + j) % 2 == 0) ? 'B' : 'N';
                    Cases.Add(new Case(couleur, i, j));
                }
            }
        }
    }

    // ============================
    // Classe abstraite Pièce
    // ============================
    public abstract class Piece
    {
        public char Couleur { get; set; } // B = blanc, N = noir
        public Case? Position { get; set; }

        public Piece(char couleur)
        {
            Couleur = couleur;
        }

        public abstract bool SeDeplacer(Case destination);
    }

    // ============================
    // Sous-classes concrètes
    // ============================

    public class Roi : Piece
    {
        public bool Echec { get; set; } = false;
        public bool ABouge { get; set; } = false;

        public Roi(char couleur) : base(couleur) { }

        public override bool SeDeplacer(Case destination)
        {
            // logique de déplacement du Roi
            return true;
        }
    }

    public class Dame : Piece
    {
        public Dame(char couleur) : base(couleur) { }

        public override bool SeDeplacer(Case destination)
        {
            // logique de déplacement de la Dame
            return true;
        }

        public bool SeDeplacerDame(Case destination)
        {
            return SeDeplacer(destination);
        }
    }

    public class Tour : Piece
    {
        public Tour(char couleur) : base(couleur) { }

        public override bool SeDeplacer(Case destination)
        {
            // logique de déplacement de la Tour
            return true;
        }
    }

    public class Fou : Piece
    {
        public Fou(char couleur) : base(couleur) { }

        public override bool SeDeplacer(Case destination)
        {
            // logique de déplacement du Fou
            return true;
        }
    }

    public class Cavalier : Piece
    {
        public Cavalier(char couleur) : base(couleur) { }

        public override bool SeDeplacer(Case destination)
        {
            // logique du déplacement du Cavalier
            return true;
        }
    }

    public class Pion : Piece
    {
        public Pion(char couleur) : base(couleur) { }

        public override bool SeDeplacer(Case destination)
        {
            // logique de déplacement du Pion
            return true;
        }

        public void SeChanger()
        {
            // promotion du pion
        }
    }

    // ============================
    // Classe Joueur
    // ============================
    public class Joueur
    {
        public char Couleur { get; set; } // B ou N
        public List<Piece> Pieces { get; set; }

        public Joueur(char couleur)
        {
            Couleur = couleur;
            Pieces = new List<Piece>();
        }
    }

    // ============================
    // Classe Coup
    // ============================
    public class Coup
    {
        public int Numero { get; set; }
        public char Couleur { get; set; } // B ou N

        public Coup(int numero, char couleur)
        {
            Numero = numero;
            Couleur = couleur;
        }
    }

    // ============================
    // Classe Partie
    // ============================
    public class Partie
    {
        public DateTime Date { get; set; }
        public string? Resultat { get; set; }

        public List<Coup> Coups { get; set; }
        public List<Joueur> Joueurs { get; set; }

        public Partie()
        {
            Date = DateTime.Now;
            Coups = new List<Coup>();
            Joueurs = new List<Joueur>();
        }
    }
}

