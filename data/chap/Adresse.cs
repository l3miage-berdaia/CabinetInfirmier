using System;
using System.Xml;
using System.Xml.Xsl;
using System.IO;
using System.Text.RegularExpressions;
using System.Xml.Serialization;

namespace CabinetInfirmier.chap
{
    [Serializable]
        // Classe représentant une adresse dans le cabinet médical.
  
    public class Adresse
    {// Champs privés pour stocker les valeurs des propriétés
        private int? numeroRue;
        private string code;
        private string villeCr;
        private string rueCr;
        
        // Propriété représentant l'étage (facultatif).
        // Sérialisé comme l'élément XML "étage".
      [XmlElement("étage")]
      public int? Etage{ get; set; }

      
      // Propriété pour le numéro de rue (facultatif).
      // Sérialisé comme l'élément XML "numéro".
      // La valeur doit être positive.
      [XmlElement("numéro")]
      public int? Numero
      {
          get=>numeroRue;
          set
          {
              if (value <= 0)
              {
                  throw new ArgumentException("le numéro doit etre positif");
              }
              numeroRue = value;
          }
      }

      
      [XmlElement("rue")]
      // Propriété pour le nom de la rue.
      // Sérialisé comme l'élément XML "rue".
      // La valeur doit être non vide et correspondre à un format valide.
      public string Rue
      {
          get=>rueCr;
          
          set
          {
              if (!Regex.IsMatch(value, @"^[A-Za-zÀ-ÖØ-öø-ÿ- ]*"))
              {
                  throw new ArgumentException("la rue  invalide");
              }
              if (string.IsNullOrEmpty(value))
              {
                  throw new ArgumentException("la rue doit pas etre vide");
              }
              rueCr = value;
          }
      }

      [XmlElement("codePostal")] 
      // Propriété pour le code postal.
      // Sérialisé comme l'élément XML "codePostal".
      // La valeur doit être non vide et respecter le format des codes postaux français.
      public string CodePostal
      {
          get => code;
          set
          {
              if (!Regex.IsMatch(value, @"^(0[1-9]|[1-9][0-9]|2A|2B|9[78])\d{3}"))
              {
                  throw new ArgumentException("le code postal invalide");
              }
              if (string.IsNullOrEmpty(value))
              {
                  throw new ArgumentException("le Code Postale  doit pas etre vide");
              }
              code = value;
          }
      }

      [XmlElement("ville")]
      // Propriété pour la ville.
      // Sérialisé comme l'élément XML "ville".
      // La valeur doit être non vide et correspondre à un format valide.
      public string Ville
      {
          get => villeCr;
          set
          {
              if (!Regex.IsMatch(value, @"^[A-Za-zÀ-ÖØ-öø-ÿ- ]*"))
              {
                  throw new ArgumentException("la ville  invalide");
              }
              if (string.IsNullOrEmpty(value))
              {
                  throw new ArgumentException("la ville doit pas etre  vide");
              }

              villeCr = value;
          }
      }

      // Constructeur par défaut requis pour la sérialisation.
      public Adresse(){}

      // Constructeur avec tous les paramètres principaux.
      public Adresse(string rue, string codePostal, string ville, int? etage = null, int? numero = null)
      {
          Rue = rue;
          CodePostal = codePostal;
          Ville = ville;
          Etage = etage;
          Numero = numero;
      }
      public bool ShoulligatoireligatoiredSerializeEtage() => Etage.HasValue;
      public bool ShouldSerializeNumero() => Numero.HasValue;
      // Retourne une représentation textuelle de l'adresse.
      public override string ToString()
        {
            return $"Rue {Rue}, CodePostale {CodePostal}, Ville  {Ville}";
        }
    }
}

