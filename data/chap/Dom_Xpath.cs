using System;
using System.Xml.Xsl;
using System.IO;
using System.Globalization;
using System.Numerics;
using System.Xml;
namespace CabinetInfirmier.chap
{
    public class Dom_Xpath
    {
        private XmlDocument xmlDoc;
        private XmlNamespaceManager nsmgr;

        
        // Classe pour effectuer diverses opérations sur un fichier XML,
        // telles que la validation, la modification et l'ajout de données.
        
       // ********************DOM***********************"
        // Constructeur qui charge un fichier XML et initialise le gestionnaire d'espaces de noms.
        public Dom_Xpath(string fileXml)
        {
            xmlDoc = new XmlDocument();
            xmlDoc.Load(fileXml);
            nsmgr = new XmlNamespaceManager(xmlDoc.NameTable);
            nsmgr.AddNamespace("cb","http://www.univ-grenoble-alpes.fr/l3miage/medical");
        }

        // Sauvegarde le document XML modifié dans un fichier.
        public void Sauvegarde(string filePath)
        {
            xmlDoc.Save(filePath);
        }

        // Récupère le nom d'un patient à partir d'un noeud XML donné.
        public string GetPatientNom(XmlNode node)
        {
            return node.SelectSingleNode("cb:nom", nsmgr)?.InnerText ?? "Inconnu";
        }

        // Exécute une requête XPath sur le document XML et retourne une liste de noeuds.
        public XmlNodeList ApplyXPath(string xpath)
        {
            return xmlDoc.SelectNodes(xpath, nsmgr);
        }

        // Vérifie si le nombre d'infirmiers est égal à 3.
        public bool Infirmiers()
        {
            var infirmiers = ApplyXPath("//cb:infirmiers/cb:infirmier");
            return infirmiers.Count == 3;
        }
        // Vérifie si le nombre de patients est égal à 4.
        public bool Patients()
        {
            var patients = ApplyXPath("//cb:patients/cb:patient");
            return patients.Count == 4;
        }
            // Compte le nombre d'éléments correspondant à une requête XPath.
        public int CountElemnts(string xpath)
        {
            var nod=ApplyXPath(xpath);
            return nod!=null? nod.Count:0;
        }
        // Vérifie si l'adresse du cabinet est complète et unique.
        public bool AdressesCabinet()
        {
            var adr = ApplyXPath("//cb:Cabinet/cb:adresse");
            return adr.Count == 1 && hasCompleteAdresse(adr[0]);
        }
        
        // Vérifie si toutes les adresses des patients sont complètes.

        public bool AdressesPatient()
        {
            var adr = ApplyXPath("//cb:Cabinet/cb:patients/cb:patient/cb:adresse");
            foreach (XmlNode node in adr)
            {
                if (!hasCompleteAdresse(node))
                {
                    return false;
                }
            }

            return true;
        }

        // Vérifie si une adresse contient une rue, un code postal et une ville.
        private bool hasCompleteAdresse(XmlNode Addsnode)
        {
          
            var rue = Addsnode.SelectSingleNode("cb:rue", nsmgr);
            var codePostal = Addsnode.SelectSingleNode("cb:codePostal", nsmgr);
            var ville = Addsnode.SelectSingleNode("cb:ville", nsmgr);
            return  rue != null && codePostal != null && ville != null;
            
        }
        // Vérifie la validité du numéro de sécurité sociale (NSS) d'un patient.
        public bool NumeroSecuriteSocial(XmlNode patientNode)
        {
            var numero = patientNode.SelectSingleNode("cb:numéro", nsmgr)?.InnerText.Replace(" ", "");
            var naissance = patientNode.SelectSingleNode("cb:naissance", nsmgr)?.InnerText;
            var sexe = patientNode.SelectSingleNode("cb:sexe", nsmgr)?.InnerText;
            if (string.IsNullOrEmpty(numero) || string.IsNullOrEmpty(naissance) || string.IsNullOrEmpty(sexe))
            {
                return false;
            }
            return ValidationNSS(numero, naissance, sexe);
        }
       
        // Valide un numéro de sécurité sociale (NSS) basé sur ses critères.
        private bool ValidationNSS(string nss, string naissaice, string sexe)
        {
            if (nss.Length != 15 || !long.TryParse(nss, out _))
            {
                return false;
            }
            string codeSexe=nss.Substring(0, 1);
            string annee = nss.Substring(1, 2);
            string mois=nss.Substring(3, 2);
            //string departement = nss.Substring(5, 2);
            string cle=nss.Substring(13, 2);

            if ((sexe == "F" && codeSexe != "2") || (sexe == "M" && codeSexe != "1"))
            {
                return false;
            }

            if ( naissaice.Length>=7 && (annee!= naissaice.Substring(2, 2) )|| mois != naissaice.Substring(5, 2))
            {
                return false;
            }
            int calculClé= 97-(int)(long.Parse(nss.Substring(0, 13)) %97);
            if (!int.TryParse(cle, out int cleInt) || cleInt < 0 || cleInt > 97)
            {
                return false;
            }

            return calculClé == cleInt;
        }
        
        public bool ContientNSS()
        {
            var pas = ApplyXPath("//cb:patients/cb:patient");
            foreach (XmlNode p in pas)
            {
                if (!NumeroSecuriteSocial(p))
                { 
                    return false;
           
                }
            }
            return true;
        }

        
        // Ajoute un nouvel infirmier au fichier XML
        public void AjouterInfirmier(string nom, string prenom)
        {
            var inf=xmlDoc.SelectSingleNode("//cb:infirmiers", nsmgr);
            int maxId = 0;
            foreach (XmlNode f in inf.SelectNodes("cb:infirmier",nsmgr))
                
            {
                if (f.SelectSingleNode("cb:nom", nsmgr)?.InnerText == nom &&
                    f.SelectSingleNode("cb:prénom", nsmgr)?.InnerText == prenom)
                { Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Cet infirmier existe déjà.");
                    Console.ResetColor();
                    return; // Empêche l'ajout d'un duplicata
                }
                int id=int.Parse(f.Attributes["id"].Value);
               if(id>maxId) maxId=id;
                
            }
            string nouvauId=(maxId+1).ToString("D3");
            
            XmlElement infNode = xmlDoc.CreateElement("infirmier", nsmgr.LookupNamespace("cb"));
            infNode.SetAttribute("id", nouvauId);
            XmlElement nomNode = xmlDoc.CreateElement("nom", nsmgr.LookupNamespace("cb"));
            nomNode.InnerText = nom;
            infNode.AppendChild(nomNode);
            XmlElement prenomInf= xmlDoc.CreateElement("prénom", nsmgr.LookupNamespace("cb"));
            prenomInf.InnerText = prenom;
            infNode.AppendChild(prenomInf);
            
            XmlElement photoNode = xmlDoc.CreateElement("photo", nsmgr.LookupNamespace("cb"));
            photoNode.InnerText = $"{prenom}.png";
            infNode.AppendChild(photoNode);
            
            inf.AppendChild(infNode);
            
        }

        

// Ajoute un patient au fichier XML avec une adresse et un NSS généré.
        public void AjouterPatient(string nom, string prenom, string rue,
            string codepostal, string ville, string naissance, string sexe, string? etage=null, string? numero=null)
        {
            XmlNode existepatient = xmlDoc.SelectSingleNode($"//cb:patient[cb:nom='{nom}' and cb:prénom='{prenom}']", nsmgr);
            if (existepatient != null)
            { Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Ce  patient deja dans fichier Xml");
                Console.ResetColor();
                return;
            }
            XmlNode patients = xmlDoc.SelectSingleNode("//cb:patients", nsmgr);
            XmlElement patientNode = xmlDoc.CreateElement("patient", nsmgr.LookupNamespace("cb"));
            XmlElement nomNode = xmlDoc.CreateElement("nom", nsmgr.LookupNamespace("cb"));
            nomNode.InnerText = nom;
            patientNode.AppendChild(nomNode);
            
            XmlElement prenomNode = xmlDoc.CreateElement("prénom", nsmgr.LookupNamespace("cb"));
            prenomNode.InnerText = prenom;
            patientNode.AppendChild(prenomNode);
            
            XmlElement SexeNode = xmlDoc.CreateElement("sexe", nsmgr.LookupNamespace("cb"));
            SexeNode.InnerText = sexe;
            patientNode.AppendChild(SexeNode);
            
            XmlElement naissanceNode = xmlDoc.CreateElement("naissance", nsmgr.LookupNamespace("cb"));
            naissanceNode.InnerText = naissance;
            patientNode.AppendChild(naissanceNode);
            string nss = GenerateNumeroSecu(sexe,naissance,codepostal);
            XmlElement nssNode = xmlDoc.CreateElement("numéro", nsmgr.LookupNamespace("cb"));
            nssNode.InnerText = nss;
            patientNode.AppendChild( nssNode);
            
            XmlElement adresseNode = xmlDoc.CreateElement("adresse", nsmgr.LookupNamespace("cb"));
            if (!String.IsNullOrEmpty(etage))
            {
                XmlElement etageNode = xmlDoc.CreateElement("étage", nsmgr.LookupNamespace("cb"));
            
                etageNode.InnerText = etage;
                adresseNode.AppendChild(etageNode);
            }

            if (!String.IsNullOrEmpty(numero))
            {
                XmlElement numeroNode = xmlDoc.CreateElement("numéro", nsmgr.LookupNamespace("cb"));
                numeroNode.InnerText = numero;
                adresseNode.AppendChild(numeroNode);
            }

            XmlElement rueNode = xmlDoc.CreateElement("rue", nsmgr.LookupNamespace("cb"));
            rueNode.InnerText = rue;
            adresseNode.AppendChild(rueNode);
            
            XmlElement Postal = xmlDoc.CreateElement("codePostal", nsmgr.LookupNamespace("cb"));
            Postal .InnerText = codepostal;
            adresseNode.AppendChild(Postal);
            
            XmlElement Villepas = xmlDoc.CreateElement("ville", nsmgr.LookupNamespace("cb"));
            Villepas.InnerText = ville;
            adresseNode.AppendChild(Villepas);
            
            patientNode.AppendChild(adresseNode);
            patients.AppendChild(patientNode);
        }
        
        

            // Génère un numéro de sécurité sociale (NSS) pour un patient.
        private string GenerateNumeroSecu(string sexe, string naissance, string codePostal,XmlNode? existePatient=null) 
        {
            if (existePatient != null)
            {
                XmlNode nssNode = existePatient.SelectSingleNode("cb:numéro", nsmgr);
                if (nssNode != null)
                {
                    return nssNode.InnerText;
                }
            }
            string chiffreSexe = sexe == "M" ? "1" : "2";

     
            string annee = naissance.Substring(2, 2);  
            string mois = naissance.Substring(5, 2);  

          
            string dept = codePostal.Substring(0, 2); 

     
            Random random = new Random();
            string commune = random.Next(0, 999).ToString("D3"); 
            string ordre = random.Next(0, 999).ToString("D3");    

       
            string numBase = $"{chiffreSexe}{annee}{mois}{dept}{commune}{ordre}";

       
            BigInteger numBaseBigInt = BigInteger.Parse(numBase);
            int cleCalculée = (int)(97 - (numBaseBigInt % 97));

           
            string nss = $"{chiffreSexe} {annee} {mois} {dept} {commune} {ordre} {cleCalculée:D2}";

            return nss;
        }
        // Ajoute une visite pour un patient existant.
        public void AjouterVisitePatient(string nomPatient, string dateVisite, string idInfirmier)
        {
            XmlNode patientNode = xmlDoc.SelectSingleNode($"//cb:patient[cb:nom='{nomPatient}']", nsmgr);
            if (patientNode != null)
            {
                XmlNode existingVisite = patientNode.SelectSingleNode($"cb:visite[@date='{dateVisite}' and @intervenant='{idInfirmier}']", nsmgr);
                if (existingVisite != null)
                { Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("La visite existe déjà pour ce patient.");
                    Console.ResetColor();
                    return;
                }
                
                XmlElement visiteNode = xmlDoc.CreateElement("visite", nsmgr.LookupNamespace("cb"));
                visiteNode.SetAttribute("date", dateVisite);
                visiteNode.SetAttribute("intervenant", idInfirmier);
                XmlElement acteNode = xmlDoc.CreateElement("acte", nsmgr.LookupNamespace("cb"));
                acteNode.SetAttribute("id", "103");
                visiteNode.AppendChild(acteNode);
                patientNode.AppendChild(visiteNode);
            }
            else
            {
                Console.WriteLine("Patient non trouvé");
            }
        }    
        
        
    }
    
}
