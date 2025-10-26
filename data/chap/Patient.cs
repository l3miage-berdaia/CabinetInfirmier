using System;
using System.Xml;
using System.Xml.Xsl;
using System.IO;

using System.Text.RegularExpressions;
using System.Xml.Serialization;

namespace CabinetInfirmier.chap
{
    [Serializable]
    [XmlRoot("patient")]
   
    
    // Classe représentant un patient dans le cabinet médical.
    // Contient des informations personnelles, une adresse, des visites et un numéro de sécurité sociale.
    public class Patient
    { 
        // Champs privés pour stocker les valeurs des propriétés
        private string _nom, _prenom, _numero;
        private Adresse _adressePatient;
        
        // Nom du patient
        // Sérialisé comme élément XML "nom"
        // Le nom doit être non vide et correspondre à un format alphabétique valide
        [XmlElement("nom")]
        public string Nom
        {
            get => _nom;
            init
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

        // Prénom du patient.
        // Sérialisé comme élément XML "prénom"
        // Le prénom doit être non vide et correspondre à un format alphabétique valide
        [XmlElement("prénom")]
        public string Prenom
        {
            get => _prenom;
            init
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
        // Sexe du patient
        // Sérialisé comme élément XML "sexe"
        // Utilise l'énumération `Sexe` (Masculin, Féminin ou Undefined)
        [XmlElement("sexe")] 
        public Sexe Sexe { get; init; } = Sexe.Undefined;
        
        // Propriété pour la date de naissance du patient, sérialisée en format XML.
        // Sérialisé comme élément XML "naissance".
        // La date est formatée en "yyyy-MM-dd".
        [XmlElement("naissance")]
        public string FormatDate
        {
            get=>Naissance.ToString("yyyy-MM-dd");
            init=>Naissance= DateTime.ParseExact(value, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
        }
        // Propriété pour la date de naissance du patient.
        // Non sérialisée directement, mais utilisée pour calculer ou afficher des données liées.
        [XmlIgnore]
        public DateTime Naissance
        {
            get; init;
        }
        
        // Numéro de sécurité sociale (NSS) du patient.
        // Sérialisé comme élément XML "numéro".
        // Le numéro doit être conforme au format français.
        [XmlElement("numéro")]
        public string Numero
        {
            get => _numero;
            init
            {
                if (!Regex.IsMatch(value, @"^([12])\s?\d{2}\s?(0[1-9]|1[0-2])\s?(0[1-9]|[1-8]\d|9[0-5]|99)\s?\d{3}\s?\d{3}\s?\d{2}"))
                {
                    throw new ArgumentException("le NSS invalide");
                }
                if (string.IsNullOrEmpty(value))
                {
                    throw new ArgumentException("le numero sécurité social doit pas etre vide");
                }

             
                _numero= value;
            }

        }
    
       
       
        
        // Adresse du patient.
        // Sérialisé comme élément XML "adresse"
        [XmlElement("adresse")]
        public Adresse AdressePatient
        {
            get => _adressePatient;
            set=>_adressePatient=value;
        }
        // Liste des visites associées au patient.
        // Sérialisé comme collection d'éléments XML "visite"
        [XmlElement("visite")] 
        public List<Visite> Visites { get; set; }
        public Patient(){}

        public Patient(string nom, string prenom, DateTime naissance,string numéro, Adresse adresse, Sexe sexe,List<Visite> visite)
        {
            Nom = nom;
            Prenom = prenom;
            Sexe = sexe;
            Naissance = naissance;
            Numero = numéro;
            AdressePatient = adresse;
            Visites = visite;
        }
        public override string ToString()
        { string v = Visites != null && Visites.Count > 0 ? string.Join("; ", Visites) : "Aucune visite pour ce patient";
            return $"Patient : {Nom} {Prenom}\n" + $"Naissance : {Naissance:yyyy-MM-dd}\n" + $"Numéro de sécurité sociale : {Numero}\n" + $"Sexe : {Sexe}\n" + $"Adresse : {AdressePatient}\n" + $"Visites : {v}\n";
        }

       
    }
}

