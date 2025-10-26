using System;
using System.Xml;
using System.Xml.Xsl;
using System.IO;
using System.Text.RegularExpressions;
using System.Xml.Serialization;
using System.Xml.Schema;


namespace CabinetInfirmier.chap
// Classe représentant un cabinet médical, permettant la manipulation et l'analyse de données XML
{
    [Serializable]
    [XmlRoot("Cabinet", Namespace = "http://www.univ-grenoble-alpes.fr/l3miage/medical")]
    public class Cabinet
    {
        // Propriété pour le nom du cabinet avec validation.
        private string _nom;

        [XmlElement("nom")]
        public string Nom
        {
            get => _nom;
            set
            {
                // Validation du nom avec une expression régulière et vérification de sa non-nullité.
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

        // Adresse du cabinet
        [XmlElement("adresse")] public Adresse AdresseCabinet { get; set; }

        // Liste des infirmiers du cabinet.
        [XmlElement("infirmiers")] public Infirmiers InfirmiersCabinet { get; set; }

        // Liste des patients du cabinet.
        [XmlElement("patients")] public Patients PatientsCabinet { get; set; }

        // Emplacement du schéma XML (attribut XSI).
        [XmlAttribute("schemaLocation", Namespace = "http://www.w3.org/2001/XMLSchema-instance")]
        public string SchemaLocation { get; set; }

        // Constructeur par défaut pour la sérialisation XML.
        public Cabinet()
        {
        }

        

        // Constructeur complet avec nom, adresse, infirmiers, patients et schéma XML.
        public Cabinet(string nom, Adresse adresse, Infirmiers infirmiers, Patients patients, string shema)
        {
            Nom = nom;
            AdresseCabinet = adresse;
            InfirmiersCabinet = infirmiers;
            PatientsCabinet = patients;
            SchemaLocation = shema;

        }
        // Affiche les informations complètes du cabinet, y compris les infirmiers et les patients
        public override string ToString()
        {
            return $"Cabinet : {Nom}\n" + $"Adresse : {AdresseCabinet}\n" + $"Infirmiers :{InfirmiersCabinet}\n" + $"Patients :{PatientsCabinet}";
        }
        
       
    }
}


    
