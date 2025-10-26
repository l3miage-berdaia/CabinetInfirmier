using System;
using System.Threading.Tasks;
using System.Xml;
using System.Text.RegularExpressions;
using System.Text.RegularExpressions;
using System.Xml.Serialization;

namespace CabinetInfirmier.chap
{ [Serializable]
    //[XmlRoot("acte")]
    public class Acte
    {
        private string _id;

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

                _id= value;
            }
        }
        public Acte(){}

        public Acte(string id)
        {
            Id = id;
        }

        public override string ToString()
        {
            return $"Acte {Id}";
        }
    }
}

