using System;
using System.Threading.Tasks;
using System.Xml;
using System.Text.RegularExpressions;
using System.Text.RegularExpressions;
using System.Xml.Serialization;


namespace CabinetInfirmier.chap
{
    
    
    [Serializable]
    // Classe représentant une visite médicale associée à un patient.
    // Contient une date, un identifiant d'intervenant et un acte médical
    [XmlRoot("Visite")]
    public class Visite
  
    {
        // Champ privé pour stocker l'identifiant de l'intervenant
        private string _intervenantId;
        
        // Propriété pour la date de la visite.
        // Non sérialisée directement, mais utilisée pour calculer ou afficher des données liées.
        [XmlIgnore] 
        public DateTime Date { get; set; }

        
        // Propriété pour la sérialisation et désérialisation de la date.
        /// Sérialisée au format XML comme attribut "date" ("yyyy-MM-dd").
        [XmlAttribute("date")]
        public string FormatDate
        {
            get=>Date.ToString("yyyy-MM-dd");
            set=>Date = DateTime.ParseExact(value, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
        }
        
        // Identifiant de l'intervenant (infirmier) responsable de la visite.
        // Sérialisé comme attribut XML "intervenant".
        // L'identifiant doit être un nombre à 3 chiffres.
        [XmlAttribute("intervenant")]
        public string Intervenant
        {
            get => _intervenantId;
            set
            {    // Validation de l'identifiant : il doit être composé de 3 chiffres
                if (!Regex.IsMatch(value, @"^[0-9]{3}$"))
                {
                    throw new ArgumentException("l'identifiant de l'intervenant doit etre composé 000 chiffre.");
                }

                _intervenantId = value;
            }
        }

        
        // Acte médical associé à la visite.
        // Sérialisé comme élément XML "acte"
        [XmlElement("acte")]
        public Acte acte { get; set; }
        public Visite(){}
        // Constructeur par défaut requis pour la sérialisation
        
        
        // Constructeur paramétré pour initialiser une visite avec ses données.
     
        //Date de la visite
        //Identifiant de l'intervenant (infirmier)
        //Acte médical associé
        public Visite(DateTime date, string intervenant, Acte acteid)
        {
            Date = date;
            Intervenant = intervenant;
            acte= acteid;
        }

        public override string ToString()
        {
            return $"Date : {Date:yyyy-MM-dd}, Intervenant : {Intervenant}, Acte : {acte?.ToString() ?? "Non existe acte"}";
        }


    }
}

