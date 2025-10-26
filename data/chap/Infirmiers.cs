using System;
using System.Xml;
using System.Xml.Xsl;
using System.IO;
using System.Text.RegularExpressions;
using System.Xml.Serialization;

namespace CabinetInfirmier.chap
{
    [Serializable]
    [XmlRoot("infirmiers")]
    // Classe représentant la liste d'infirmiers.
   
    public class Infirmiers
    {
        // Liste des infirmiers, sérialisée sous forme d'éléments XML "infirmier"
       [XmlElement("infirmier")]
       public List<Infirmier> ListeInfirmiers { get; set; } = new List<Infirmier>();
       
       // Constructeur par défaut requis pour la sérialisation.
       public Infirmiers(){}
       
       // Constructeur permettant d'initialiser la liste des infirmiers.

       public Infirmiers(List<Infirmier> infirmiers)
       {
           ListeInfirmiers = infirmiers;
       }
       // Ajoute un infirmier à la liste si son ID est unique.
       public void idUnique(Infirmier infirmier)
       {
           if (ListeInfirmiers.Any(j => j.Id == infirmier.Id))
           {
               throw new ArgumentException($"id de infirmier doit etre unique {infirmier.Id}");
           }
           ListeInfirmiers.Add(infirmier);
       }

       // Vérifie si un infirmier avec un ID donné existe dans la liste.
       public bool ExisteinInfirmier(string id)
       {
           return ListeInfirmiers.Any(j => j.Id == id);
       }
       // Vérifie si tous les intervenants d'une liste de visites existent dans la liste des infirmiers.
       public bool VerifecationExistentsIntervenant(List<Visite> visite)
       {
           bool existent = true;
           foreach (var v in visite)
           {
               if (!ExisteinInfirmier(v.Intervenant))
               {
                   Console.WriteLine($"l'infirmier avec l'ID {v.Intervenant} il la pas fait une visite ");
                   Console.WriteLine("il existe pas dans la liste des infermieres");
                   existent = false;
                   
               }
           }
           return existent;
       }
       
       public override string ToString()
       {
           if (ListeInfirmiers ==null || !ListeInfirmiers.Any())
           {
               return "La liste des infirmiers est vide.";
           }
           string res = "";
           foreach (Infirmier infirmier in ListeInfirmiers)
           {
               res += $"\n{infirmier}\n";
           }
           return res;
       }
    }
}



   