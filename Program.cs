


using System.Data;
using System.Xml;

using CabinetInfirmier.chap;

public class Program
{
    public static async Task Main(string[] args)
    {
        // Déclaration des chemins pour les fichiers XML, XSD, XSLT, et les sorties.
        string schemaNamespace = "http://www.univ-grenoble-alpes.fr/l3miage/medical";
        string schemaLocation = "http://www.univ-grenoble-alpes.fr/l3miage/medical ../xsd/cabinet.xsd";
        AppContext.SetSwitch("Switch.System.Xml.AllowDefaultResolver", true);
        string cabinetXmlPath = Path.Combine("..", "..", "..", "data", "xml", "cabinet.xml");
        string cabinetXsdPath =  Path.Combine("..", "..", "..", "data", "xsd", "cabinet.xsd");
        string cabinetHtmlOutput = Path.Combine("..", "..", "..", "data", "html", "cabinet.html");
        
        string cabinetXslt =Path.Combine("..", "..", "..", "data", "xslt", "cabinet.xsl");
        string patientXmlXslt = Path.Combine("..", "..", "..", "data", "xslt", "patient_xml.xsl");
        string patientHtmlXslt = Path.Combine("..", "..", "..", "data", "xslt", "patient_html.xsl");
        
        string idInfirmier = "001";
        string idInfirmierNonExist = "009";
        string nomPatientnonExiste="Alexander";
        string patientName = "Orouge";
        string patientXmlOutput = Path.Combine("..", "..", "..", "data", "xml", $"{patientName}.xml");
        string patientHtmlOutput = Path.Combine("..", "..", "..", "data", "html", $"{patientName}.html");
        string adresseXmlPath = Path.Combine("..", "..", "..", "data", "xml", "adresse.xml");
        string adresseXmlPathRO = Path.Combine("..", "..", "..", "data", "xml", "adresseRO.xml");
        string infirmierXmlPathRO = Path.Combine("..", "..", "..", "data", "xml", "infirmierRO.xml");
        string infirmierXml=Path.Combine("..", "..", "..", "data", "xml", "infirmier.xml");
        string ChemeinsInfirmiers = Path.Combine("..", "..", "..", "data", "xml", "infirmiers.xml");
        string ChemeinsVisite = Path.Combine("..", "..", "..", "data", "xml", "visite.xml");
        string patientXmlPath=Path.Combine("..", "..", "..", "data", "xml", "patient.xml");
        string ChemeinsPatients = Path.Combine("..", "..", "..", "data", "xml", "patients.xml");
        string cabinetTest=Path.Combine("..", "..", "..", "data", "xml", "cabinetSerialisation.xml");
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("***********************Génération du Fichier XML et HTML *******************************");
        Console.ResetColor();
        // Validation du fichier XML avec le fichier XSD
       XMLUtils.ValidateXmlFileAsync(schemaNamespace, cabinetXsdPath, cabinetXmlPath);
       
       // Vérification et transformation des données pour un infirmier existant
        if (XMLUtils.ExisteIdInfermier(cabinetXmlPath, idInfirmier))
        {
            XMLUtils.XslTransform(cabinetXmlPath, cabinetXslt, cabinetHtmlOutput, idInfirmier);
        }
        else
        {
            Console.WriteLine($"il existe pas un infermier avec id :  {idInfirmier}");
        }

        // Test avec un ID d'infirmier inexistant pour La Transformation 
        Console.WriteLine($"LE TEST DE ID INFERMIER n'existe pas un xml :");
        if (XMLUtils.ExisteIdInfermier(cabinetXmlPath,  idInfirmierNonExist))
        {
            XMLUtils.XslTransform(cabinetXmlPath, cabinetXslt, cabinetHtmlOutput,  idInfirmierNonExist);
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"il existe pas un infirmier avec id :  {idInfirmierNonExist}");
            Console.ResetColor();
        }
        
        // Vérification et transformation pour un patient existant
        if (XMLUtils.ExistenomPatient(cabinetXmlPath, patientName))
        {
            XMLUtils.XslTransform(cabinetXmlPath, patientXmlXslt, patientXmlOutput, patientName);
            XMLUtils.XslTransform(patientXmlOutput,patientHtmlXslt, patientHtmlOutput);
        }
        else
        {
            Console.WriteLine($"il existe pas un patient avec le nom :  {patientName}");
        }
        if (XMLUtils.ExistenomPatient(cabinetXmlPath, nomPatientnonExiste))
        {
            XMLUtils.XslTransform(cabinetXmlPath, patientXmlXslt, patientXmlOutput, nomPatientnonExiste);
            XMLUtils.XslTransform(patientXmlOutput,patientHtmlXslt, patientHtmlOutput);
        }
        else
        {     Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"il existe pas un patient avec le nom :  {nomPatientnonExiste}");
            Console.ResetColor();
        }
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("**********************LE XML READER********************");
        Console.ResetColor();
        // Analyse globale du fichier XML
        Console.WriteLine("----------------------------------------------------------");
        Adresse adresseCabinet = new Adresse( "rue de la Chimie", "38000", "Grenoble",2,14);
        CabinetXmlReader c = new CabinetXmlReader("Soins à Grenoble", adresseCabinet);
        c.AnalyseGlobale(cabinetXmlPath);
        Console.WriteLine("----------------------------------------------------------");
        c.RechercheElement(cabinetXmlPath,"ville");
        // Extraction et affichage des noms
        c.TouslesNoms(cabinetXmlPath);
        Console.WriteLine("----------------------------------------------------------");
        // Extraction et affichage des noms des Infirmires
        c.lesNomInfirmiers(cabinetXmlPath);
        Console.WriteLine("----------------------------------------------------------");
        // Comptage des actes
        c.CountActes(cabinetXmlPath);
        Console.WriteLine("----------------------------------------------------------");
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("********************DOM***********************");
        Console.ResetColor();
        // Tests de validation avec la classe ` DOM_Xpath `
        Dom_Xpath v = new Dom_Xpath(cabinetXmlPath);
        Console.WriteLine("le test pour les infirmiers");
        bool inf = v.Infirmiers();
    
        Console.WriteLine($"le nombre d'infirmiers juste ?: {inf}");
        Console.WriteLine("----------------------------------------------------------");
        Console.WriteLine("le test pour les Patients :");
        bool p = v.Patients();
        Console.WriteLine($"le nombre patients juste ?: {p}");
        Console.WriteLine("----------------------------------------------------------");
        Console.WriteLine("le test Adresse de Patients :");
        bool a = v.AdressesPatient();
        Console.WriteLine($"les adresses des patients sont complètes?: {a}");
        Console.WriteLine("----------------------------------------------------------");
        Console.WriteLine("le test Adresse du Cabinet :");
        bool ca = v.AdressesCabinet();
        Console.WriteLine($"les adresses de Cabinet Completé?: {ca}");
        Console.WriteLine("----------------------------------------------------------");
        Console.WriteLine("le test  pour le Numero de sécurité");
        bool nss = v.ContientNSS();
        Console.WriteLine($"Tous le numero de securité sociale sont valides ?: {nss}");
        Console.WriteLine("----------------------------------------------------------");
        
        // Vérification des numéros de sécurité sociale pour chaque patient
        Console.WriteLine("le test  pour la validation  le Numero de sécurité");
        var patientNode = v.ApplyXPath("//cb:patients/cb:patient");
        foreach (XmlNode pn in patientNode)
        {
            bool ns = v.NumeroSecuriteSocial(pn);
            string nom = v.GetPatientNom(pn);
            Console.WriteLine($"Patient: {nom} nss valide ?: {ns}");
        }
        Console.WriteLine("----------------------------------------------------------");

        Console.WriteLine(" le nombre tolate des élements  de patients et infirmiers");
        // Comptage des infirmiers qui dans Cabinet.xml
        int nInf = v.CountElemnts("//cb:infirmiers/cb:infirmier");
        // Comptage des Patients qui dans Cabinet.xml
        int nP = v.CountElemnts("//cb:patients/cb:patient");
        Console.WriteLine($"nombre d'infirmiers: {nInf}");
        Console.WriteLine("----------------------------------------------------------");
        Console.WriteLine($"nombre patients:  {nP}");
        Console.WriteLine("----------------------------------------------------------");
        // Ajout d'un infirmier et d'un patient
       v.AjouterInfirmier("Némard","Jean");
       v.AjouterPatient("berdai", "Aymane", "df", "38000", "grenoble", "2003-12-12", "M");
        v.AjouterVisitePatient("berdai","2024-10-28","002"); 
        v.Sauvegarde(cabinetXmlPath);
        Console.WriteLine("----------------------------------------------------------");
        
        // Sérialisation et désérialisation d'une adresse
        Adresse adrSerialisation = new Adresse("rue de la liberté", "38000", "Grenoble",2,13);
       Console.WriteLine("Sérialisation de l'adresse dans un fichier  adresse.xml");
       XMLUtils.Serialization(adrSerialisation, adresseXmlPath);
       Adresse adrDeserialize = XMLUtils.Deserialization<Adresse>(adresseXmlPath);
       Console.WriteLine("Adresse DésérializeRO : "+adrDeserialize);
       Console.WriteLine("----------------------------------------------------------");
       AdresseRO adrROserilisation= new AdresseRO( 2,18,"rue vercors","Grenoble","38000");
       XMLUtils.Serialization(adrROserilisation,adresseXmlPathRO   );
       Console.WriteLine("----------------------------------------------------------");
       AdresseRO adrDeserializeRO = XMLUtils.Deserialization<AdresseRO>(adresseXmlPathRO);
       Console.WriteLine("Adresse Désérialize : "+adrDeserializeRO);
       
       Console.WriteLine("----------------------------------------------------------");
       InfirmierRO fRO = new InfirmierRO("002","Berdai", "Aymane");
       XMLUtils.Serialization(fRO, infirmierXmlPathRO);

       Console.WriteLine("----------------------------------------------------------");
       InfirmierRO infDeserializationRO= XMLUtils.Deserialization<InfirmierRO>(infirmierXmlPathRO);
       Console.WriteLine($"La Déserialisation d'un infirmier {infDeserializationRO}");
       // Sérialisation et désérialisation d'un infirmier
       Console.WriteLine("----------------------------------------------------------");
       Infirmier f1 = new Infirmier("002","Berdai", "Aymane");
       XMLUtils.Serialization(f1, infirmierXml);
       Console.WriteLine("----------------------------------------------------------");
       Infirmier infDeserialization= XMLUtils.Deserialization<Infirmier>(infirmierXml);
       Console.WriteLine($"La Déserialisation d'un infirmier {infDeserialization}");
       
       // Création d'un cabinet complet et sérialisation
       Console.ForegroundColor = ConsoleColor.Green;
       Console.WriteLine("**************LA SERIALISATION ****************");
       Console.ResetColor();
       // Création des adresses pour les patients
       Adresse adrCbn = new Adresse("Rue de Notre Dame","69000","lyon",2,14);
       Adresse adrP1= new Adresse("Rue de vercors","38000","Grenoble",2,15);
       Adresse adrP2=new Adresse("Rus cours Biriat","38100","Grenoble",7,2);
       Adresse adrP3=new Adresse("bd Josef vallier","38000","Grenoble",4,12);
       
       // Création d'une liste de visites médicales
       List<Visite> lesVisites = new List<Visite>
       {
           new Visite(new DateTime(2024,05,03), "001", new Acte("300")),
           new Visite( new DateTime(2023,04,16), "002", new Acte("111")),
           new Visite(new DateTime(2023,04,12), "003", new Acte("101"))
       };
       Visite vs = new Visite(new DateTime(2024, 05, 03), "001", new Acte("300"));
      XMLUtils.Serialization(vs,ChemeinsVisite);
      Visite z=XMLUtils.Deserialization<Visite>(ChemeinsVisite);
      Console.WriteLine($" la Visite est : {z}");
       // Création d'une liste d'infirmiers avec leurs informations (ID, nom, prénom, photo)
       List<Infirmier> infirmiersList = new List<Infirmier>
       {
           new Infirmier("001","Alice", "Dupont"),
           new Infirmier("002","Bob", "Martin"),
           new Infirmier("003","Sadiki", "Mossab"),
       };

       // Initialisation de la liste des infirmiers et ajout avec vérification d'ID unique
       Infirmiers lesInfirmiers =new Infirmiers();
       try
       {
           foreach (var i in infirmiersList)
           {
                lesInfirmiers.idUnique(i);
           }
           Console.WriteLine("les ID passe Bien dans la serialisation");
       }

       catch (ArgumentException e)
       {    // Gestion d'une exception si un ID d'infirmier est dupliqué
           Console.WriteLine(e.Message);
       }

        // Vérifie que tous les intervenants dans les visites existent dans la liste des infirmiers
         if (lesInfirmiers.VerifecationExistentsIntervenant(lesVisites))
       {
           Console.WriteLine("pour les id de intervenant passe bien dans la serialisation ");
       }

      
       XMLUtils.Serialization(lesInfirmiers, ChemeinsInfirmiers);
       Infirmiers listinf = XMLUtils.Deserialization<Infirmiers>(ChemeinsInfirmiers);
       Console.WriteLine($"la Désérialisation de la liste des infirmiers\n  {listinf}");
       Console.WriteLine("----------------------------------------------------------");
       // Création des patients avec leurs informations et visites associées
       Patient p1 = new Patient("Jean", "Valjean", new DateTime(2011, 8, 2), "1 11 08 33 063 035 21", adrP1, Sexe.Masculin, new List<Visite> { lesVisites[0], lesVisites[1] });
       XMLUtils.Serialization(p1,patientXmlPath);
       Console.WriteLine("----------------------------------------------------------");
       Console.WriteLine("La Déserialisation du Patient");
       Patient Pdez =XMLUtils.Deserialization<Patient>(patientXmlPath);
      Console.WriteLine(Pdez.ToString());
       Patient p2 = new Patient("Berdai", "Aymane", new DateTime(2003, 12, 12), "1 75 03 73 065 692 52", adrP2, Sexe.Masculin, new List<Visite> { lesVisites[1], lesVisites[2] });
       Patient p3 = new Patient("Orouge", "Elvire", new DateTime(1982, 03, 18), "2 82 03 69 023 052 18", adrP3, Sexe.Feminin, new List<Visite> { lesVisites[1]});
      
       // Création de la liste des patients
       Patients listePatient = new Patients(new List<Patient> { p1, p2,p3 });
       XMLUtils.Serialization(listePatient,ChemeinsPatients);
       Patients listePatients = XMLUtils.Deserialization<Patients>(ChemeinsPatients);
       Console.WriteLine($"La Désérialisation de la liste patients\n  {listePatients}");
       Console.WriteLine("----------------------------------------------------------");
       Cabinet c1 = new Cabinet("Cabinet Madical", adrCbn, lesInfirmiers, listePatient,schemaLocation);
       
       XMLUtils.Serialization(c1, cabinetTest);
       
       //la Validation de fichier Xml avant la Dserialisation et apres la Sérialisation
       XMLUtils.ValidateXml(cabinetTest,cabinetXsdPath);
       Console.WriteLine("----------------------------------------------------------");
       // Désérialisation et affichage des informations du cabinet
        Cabinet cab = XMLUtils.Deserialization<Cabinet>(cabinetTest);
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("*******************LA DESERIALISATION ************************"); 
        Console.ResetColor();
        // Affiche toutes les informations du cabinet, y compris infirmiers et patients
        Console.WriteLine($"Déserialisation de Cabinet: {cab}");




    }
}



