using System;
using System.Xml;
using System.Xml.Xsl;
using System.IO;
using System.Text.RegularExpressions;
using System.Xml.Serialization;



namespace CabinetInfirmier.chap
{
    [Serializable]
    [XmlRoot("patients")]
    // Classe représentant une collection de patients dans le cabinet médical.
    public class Patients
    {
     [XmlElement("patient")]
     // Liste des patients, sérialisée comme une collection d'éléments XML "patient"
     public List<Patient> Listepatients { get; set; } = new List<Patient>();
     public Patients(){}
    
     // Constructeur par défaut requis pour la sérialisation
     // Constructeur permettant d'initialiser la liste des patients avec une liste existante
     public Patients(List<Patient> patients)
     {
         Listepatients = patients;
     }
     //la méthode ToString pour afficher les informations des patients
     public override string ToString()
     {
         if (Listepatients == null || Listepatients.Count == 0)
         {
             return "La liste des patients est vide.";
         }

         string  res = "Liste des patients :\n";
         foreach (Patient patient in Listepatients)
         {
             res += patient + "\n";
         }

         return res;
     }
     
     
    }
    
}

