using System;
using System.Xml;
using System.Xml.Xsl;
using System.IO;
using System.Text.RegularExpressions;
using System.Xml.Serialization;

namespace CabinetInfirmier.chap;
[Serializable]
// Énumération représentant le sexe d'une personne (patient ou infirmier)
// Utilisée pour sérialiser et désérialiser les valeurs à partir de données XML
public enum Sexe
{   // Représente le sexe féminin, sérialisé sous la valeur "F"
    [XmlEnum("F")]
    Feminin,
    // Représente le sexe masculin, sérialisé sous la valeur "M"
    [XmlEnum("M")]
    Masculin,
    // Représente un sexe non défini ou inconnu, sérialisé sous une valeur vide
    [XmlEnum("")]
    Undefined
}