using System;
using System.Xml;
using System.Xml.Xsl;
using System.IO;
using System.Text.RegularExpressions;
using System.Xml.Serialization;

namespace CabinetInfirmier.chap
{
    [Serializable]
    [XmlRoot("infirmier")]
    // Classe représentant un infirmier dans le cabinet médical.
    public class Infirmier
    {
        private string _nom, _id,_prenom, _photo;

        /// Identifiant de l'infirmier.
        /// Sérialisé comme attribut XML "id".
        /// L'ID doit être composé de 3 chiffres (exemple : "001")
        [XmlAttribute("id")]
        public string Id
        {
            get=>_id;
            set
            {
                if (!Regex.IsMatch(value, @"^[0-9]{3}$"))
                {
                    throw new ArgumentException("l'identifiant d'acte doit etre composé 000 chiffre.");
                }
                if (string.IsNullOrEmpty(value))
                {
                    throw new ArgumentException("le ID  doit pas etre vide");
                }

                _id= value;
            }
        }
 
        /// Nom de l'infirmier.
        /// Sérialisé comme élément XML "nom".
        /// Le nom doit être non vide et correspondre à un format valide.
        [XmlElement("nom")]
        public string Nom
        {
            get => _nom;
            set
            {
                if (!Regex.IsMatch(value, @"^[A-Za-zÀ-ÖØ-öø-ÿ- ]*"))
                {
                    throw new ArgumentException("le nom invalide");
                }
                if (string.IsNullOrEmpty(value))
                {
                    throw new ArgumentException("le nom doit pas etre vide");
                }

                _nom = value;
            }

        }

        // Prénom de l'infirmier.
        // Sérialisé comme élément XML "prénom".
        // Le prénom doit être non vide et correspondre à un format valide
        [XmlElement("prénom")]
        public string Prenom
        {
            get => _prenom;
            set
            {
                if (!Regex.IsMatch(value, @"^[A-Za-zÀ-ÖØ-öø-ÿ- ]*"))
                {
                    throw new ArgumentException("le prénom invalide");
                }
                if (string.IsNullOrEmpty(value))
                {
                    throw new ArgumentException("le prénom doit pas etre vide");
                }

                _prenom = value;
            }

        }
        
        // Photo de l'infirmier
        // Sérialisé comme élément XML "photo"
        // Le fichier doit avoir une extension valide (.png ou .jpg)

        [XmlElement("photo")]
        public string Photo
        {
            get => _photo;
            set
            {
                if (!Regex.IsMatch(value, @".*\.(png|jpg)$"))
                {
                    throw new ArgumentException("la photo doit etre au format .png ou .jpg");
                }
                if (string.IsNullOrEmpty(value))
                {
                    throw new ArgumentException("la Photo doit pas etre vide");
                }

                _photo = value;
            }

        }

        public Infirmier(){}
        
        // Constructeur paramétré pour initialiser un infirmier avec ses données.
    
        //Identifiant de l'infirmier (3 chiffres)
        //Nom de l'infirmier
        //Prénom de l'infirmier
        //Chemin ou nom du fichier photo de l'infirmier

        public Infirmier( string id,string nom, string prenom)
        {
            Id = id;
            Nom = nom;
            Prenom = prenom;
            Photo = $"{prenom}.png";
        }

        // Affiche les informations de l'infirmier dans la console
        // Utilisé principalement après une désérialisation pour vérifier les données
        public override string ToString()
        {
            return $"infirmier  ID: {Id},  Nom: {Nom}, Prenom: {Prenom}, Photo: {Photo}";
           
        }

      
    }
}