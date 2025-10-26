using System;
using System.Xml;
using System.Xml.Xsl;
using System.IO;
using System.Text.RegularExpressions;
using System.Xml.Serialization;

namespace CabinetInfirmier.chap
{
    


[ Serializable ]

    public class AdresseRO
    {
        private int? _etage;
        private string villeCr;
        private int? numeroRue;
        private string code;
        private string rueCr;
        
        [XmlElement("étage")]
        public int? Etage
        {
            get => _etage;
            init
            {
                if ( value < 0)
                    throw new ArgumentException("L'étage ne peut pas être négatif.");
                _etage = value;
            }
        }
        

        [XmlElement("numéro")]
       public int? Numero
      {
          get=>numeroRue;
          init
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
          
          init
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
          init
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
          init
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
        private string _codePostal;

        public AdresseRO(){}
        
        public AdresseRO(int? etage, int? numero, string rue, string ville, string codePostal)
        {
            Etage = etage;
            Numero = numero;
            Rue = rue;
            Ville = ville;
            CodePostal = codePostal;
        }

        public override string ToString()
        {
            return $" Rue : {Rue} , Ville : {Ville} , CodePostal : {CodePostal}";
        }
    }
}