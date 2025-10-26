
using System;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Schema;
using System.Xml.XPath;
using System.Xml.Xsl;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Serialization;

namespace CabinetInfirmier.chap
{
    public static class XMLUtils
{
    

    // Valide un fichier XML en utilisant un fichier XSD
    //Namespace associé au schéma XSD
    //Chemin du fichier XSD
    //Chemin du fichier XML à valider
    public static async Task ValidateXmlFileAsync(string schemaNamespace, string xsdFilePath, string xmlFilePath)
    {
        var settings = new XmlReaderSettings
        {
            Async = true
        };
        settings.Schemas.Add(schemaNamespace, xsdFilePath);
        settings.ValidationType = ValidationType.Schema;
        settings.ValidationEventHandler += ValidationCallBack;
        Console.WriteLine($"Nombre de shemas utilisés dans la validation:{settings.Schemas.Count}");
        using (var reader = XmlReader.Create(xmlFilePath, settings))
            try
            {
                while (await reader.ReadAsync())
                {
                }

                Console.WriteLine(" la Validation réussite");
            }
            catch (XmlException ex)
            {
                Console.WriteLine($"Erreur de lecture du fichier xml,{ex.Message}");
            }
    }

    private static void ValidationCallBack(object? sender, ValidationEventArgs e)
    {
        if (e.Severity == XmlSeverityType.Warning)
        {
            Console.WriteLine("WAENING :" + e.Message);
        }
        else if (e.Severity == XmlSeverityType.Error)

        {
            Console.WriteLine("ERROR:" + e.Message);
        }
    }
// Vérifie si un infirmier avec un ID donné existe dans un fichier XML
    public static bool ExisteIdInfermier(string xmlFilePath, string id)
    {
        var xmlDoc = new XmlDocument();
        xmlDoc.Load(xmlFilePath);
        XmlNamespaceManager nsmgr = new XmlNamespaceManager(xmlDoc.NameTable);
        nsmgr.AddNamespace("cb","http://www.univ-grenoble-alpes.fr/l3miage/medical");
        XmlNode infirmierId=xmlDoc.SelectSingleNode($"//cb:infirmier[@id='{id}']", nsmgr);
        return infirmierId != null;
    }
    //Vérifie si un patient avec un nom donné existe dans un fichier XML.
    public static bool ExistenomPatient(string xmlFilePath, string nomP)
    {
        var xmlDoc = new XmlDocument();
        xmlDoc.Load(xmlFilePath);
        XmlNamespaceManager nsmgr = new XmlNamespaceManager(xmlDoc.NameTable);
        nsmgr.AddNamespace("cb","http://www.univ-grenoble-alpes.fr/l3miage/medical");
        XmlNode patient=xmlDoc.SelectSingleNode($"//cb:patient[cb:nom='{nomP}']", nsmgr);
        return patient != null;
    }

    
    
    
    

    // Applique une transformation XSLT à un fichier XML.
    //
    //Chemin du fichier XML source
    //Chemin du fichier XSLT
    //Chemin du fichier XML résultant
    //Valeur optionnelle pour un paramètre XSLT
    public static void XslTransform(string xmlFilePath, string xsltFilePath, string outputFilePath,
        string? parameterValue = null)
    {
        try
        {
            var xslt = new XslCompiledTransform();
            var settings = new XsltSettings(true, true);
            var resolver = new XmlUrlResolver();
            xslt.Load(xsltFilePath, settings, resolver);
            var arguments = new XsltArgumentList();
            if (parameterValue != null)
            {
                arguments.AddParam("destinedId", "", parameterValue);
                arguments.AddParam("destinedName", "", parameterValue);
            }

            using var writer = XmlWriter.Create(outputFilePath, xslt.OutputSettings);
            xslt.Transform(new XPathDocument(xmlFilePath), arguments, writer);
            Console.WriteLine($"La Transformation avec  sucess :{outputFilePath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erreur de transformation,{ex.Message}");
        }

    }

    
   
    // Sérialise un objet en XML
    
    //Type de l'objet à sérialiser
    //Objet à sérialiser
    //Chemin du fichier XML de sortie
    public static void Serialization<T>(T obj, string outputFilePath)
    {
        XmlSerializer serializer = new XmlSerializer(typeof(T));
        try
        {
            using (StreamWriter sw = new StreamWriter(outputFilePath))
            {
                // Sérialisation de l'objet
                serializer.Serialize(sw, obj);
                
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"la serialisation passe bien ,{outputFilePath}");
                Console.ResetColor();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erreur de serialization,{ex.Message}");
        }
      
    }
    
    
    // Désérialise un fichier XML en un objet.

    //Type de l'objet à désérialiser
    //Chemin du fichier XML
    public static T Deserialization<T>(string xmlFilePath)
    {
        XmlSerializer serializer = new XmlSerializer(typeof(T));
        try
        {
            using (StreamReader sr = new StreamReader(xmlFilePath))
            {
                T r = (T)serializer.Deserialize(sr);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"Désérialisation réussie de fichier {xmlFilePath}");
                Console.ResetColor();
                return r;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erreur lors de la désérialisation : {ex.Message}");
            throw; 
        }
    }
    
    public static void ValidateXml(string xmlFilePath, string xsdFilePath)
    {
        XmlReaderSettings settings = new XmlReaderSettings();
        settings.Schemas.Add(null, xsdFilePath);
        settings.ValidationType = ValidationType.Schema;
        settings.ValidationEventHandler += (sender, e) =>
        {
            throw new Exception($"Validation Error: {e.Message}");
        };

        using (XmlReader reader = XmlReader.Create(xmlFilePath, settings))
        {
            while (reader.Read()) { }
        }

        Console.WriteLine("Validation réussie : le fichier XML est conforme au schéma XSD.");
    }

    
}


}




