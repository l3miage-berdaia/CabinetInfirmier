using System;
using System.Xml;
using System.Xml.Xsl;
using System.IO;
using System.Text.RegularExpressions;
using System.Xml.Serialization;

namespace CabinetInfirmier.chap
{

[XmlRoot("infirmier")]
[ Serializable ]

    public class InfirmierRO
    {
        private string _id;
        private string _nom;
        private string _prenom;
        private string _photo;
        
        [XmlAttribute("id")]
        public string Id
        {
            get => _id;
            init
            {
                if (!Regex.IsMatch(value, @"^[0-9]{3}$"))
                    throw new ArgumentException("L'ID doit être un nombre à 3 chiffres.");
                _id = value;
            }
        }
        

        [XmlElement("nom")]
        public string Nom
        {
            get => _nom;
            init
            {
                if (!Regex.IsMatch(value, @"^[A-Za-zÀ-ÖØ-öø-ÿ- ]*"))
                    throw new ArgumentException("Le nom invalide.");
                _nom = value;
            }
        }
        

        [XmlElement("prénom")]
        public string Prenom
        {
            get => _prenom;
            init
            {
                if (!Regex.IsMatch(value, @"^[A-Za-zÀ-ÖØ-öø-ÿ- ]*"))
                    throw new ArgumentException("Le prénom invalide.");
                _prenom = value;
            }
        }
       

        [XmlElement("photo")]
        public string Photo
        {
            get => _photo;
            init
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentNullException("La photo ne peut pas être nulle ou vide.");
                _photo = value;
            }
        }

        public InfirmierRO(){}
        
        public InfirmierRO(string id, string nom, string prenom)
        {
            Id = id;
            Nom = nom;
            Prenom = prenom;
            Photo = $"{prenom}.png"; 
        }

        public override string ToString()
        {
            return $"Id: {Id}, Nom: {Nom}, Prenom: {Prenom} , Photo: {Photo}";
        }
    }
    
}