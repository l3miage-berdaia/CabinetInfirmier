
using System;
using System.Xml;
using System.Xml.Xsl;
using System.IO;
using System.Text.RegularExpressions;
using System.Xml.Serialization;
using System.Xml.Schema;
namespace CabinetInfirmier.chap;

public class CabinetXmlReader


{
    public Adresse AdresseCabinet { get; set; }
    public String NomCabinet { get; set; }
    // Constructeur avec le nom et l'adresse du cabinet.
    public CabinetXmlReader(string nom, Adresse adresse)
    {
        NomCabinet = nom;
        AdresseCabinet = adresse;
    }
    //"**********************LE XML READER********************";

        // Analyse le fichier XML globalement et affiche des informations sur ses éléments.
        public void AnalyseGlobale(string filepath)
        {
            using (XmlReader reader = XmlReader.Create(filepath))
            {
                while (reader.Read())
                {
                    switch (reader.NodeType)
                    {
                        case XmlNodeType.XmlDeclaration:
                            Console.WriteLine("Found Xml Declaration<?xml version=\"1.0\" encoding=\"utf-8\"?>");
                            break;

                        case XmlNodeType.Element:
                            Console.WriteLine($"Enter dans l'élément: {reader.Name},Valeur: {reader.Value}");
                            for (int i = 0; i < reader.AttributeCount; i++)
                            {
                                reader.MoveToAttribute(i);
                                Console.WriteLine($"Attribute:NOM {reader.Name},Valeur: {reader.Value}");
                            }

                            reader.MoveToElement();
                            break;
                        case XmlNodeType.CDATA:
                            Console.WriteLine("Found CData part : <![CDATA[{0}]]>", reader.Value);
                            break;
                        case XmlNodeType.EndElement:
                            Console.WriteLine($"Sortire de l'élement est : {reader.Name}");
                            break;
                        case XmlNodeType.Text:
                            Console.WriteLine($"le Text est :  {reader.Value}");
                            break;

                        case XmlNodeType.DocumentType:
                            Console.WriteLine("Entreé dans le document ");
                            break;
                        case XmlNodeType.Document:
                            break;
                        case XmlNodeType.Comment:
                            Console.WriteLine($"Comment : {reader.Value}");
                            break;
                        case XmlNodeType.Whitespace:
                            Console.WriteLine("[WS]");
                            break;
                        default:
                            Console.WriteLine("Other node of type {0} with value {1}", reader.NodeType, reader.Value);
                            break;
                    }
                }
            }
        }


        // Affiche tous les noms dans le fichier XML.
        public void TouslesNoms(string filepath)
        {

            using (XmlReader reader = XmlReader.Create(filepath))
            {
                reader.MoveToContent();
                while (reader.Read())
                {
                    switch (reader.NodeType)
                    {
                        case XmlNodeType.Element:
                            if (reader.IsStartElement("nom"))
                            {
                                reader.Read();
                                if (reader.NodeType == XmlNodeType.Text)
                                {
                                    Console.WriteLine($"les NOM: {reader.Value}");
                                }
                            }

                            break;

                    }
                }
            }

        }

        // Affiche les noms de tous les infirmiers dans le fichier XML.
        public void lesNomInfirmiers(string filepath)
        {
            using (XmlReader reader = XmlReader.Create(filepath))
            {
                bool trouve = false;
                while (reader.Read())
                {

                    switch (reader.NodeType)
                    {
                        case XmlNodeType.Element:
                            if (reader.IsStartElement("infirmier"))
                            {
                                trouve = true;
                            }
                            else if (trouve && reader.IsStartElement("nom"))
                            {
                                reader.Read();
                                if (reader.NodeType == XmlNodeType.Text)
                                {
                                    Console.WriteLine($"les NOM d'infermier : {reader.Value}");
                                }
                            }

                            break;
                        case XmlNodeType.EndElement:
                            if (reader.Name == "infirmier")
                            {
                                trouve = false;
                            }

                            break;
                    }
                }
            }
        }

        // Compte le nombre d'actes dans le fichier XML.
        public int CountActes(string filepath)
        {
            int cmp = 0;
            using (XmlReader reader = XmlReader.Create(filepath))
            {
                reader.MoveToContent();
                while (reader.Read())
                {
                    switch (reader.NodeType)
                    {
                        case XmlNodeType.Element:
                            if (reader.IsStartElement("acte"))
                                cmp++;
                            break;
                    }
                }
            }

            Console.WriteLine($"Nombre total actes : {cmp}");
            return cmp;

        }
        
        
        public void RechercheElement(string filepath, string elementRecherche)
        {
            using (XmlReader reader = XmlReader.Create(filepath))
            {
                Console.WriteLine($"Recherche des éléments '{elementRecherche}' dans le document XML.");

                while (reader.Read())
                {
                    if (reader.NodeType == XmlNodeType.Element && reader.Name == elementRecherche)
                    {
                        reader.Read(); 
                        if (reader.NodeType == XmlNodeType.Text)
                        {
                            Console.WriteLine($"{elementRecherche} trouvé est  : {reader.Value}");
                        }
                    }
                }

                Console.WriteLine($"Fin de la recherche des éléments '{elementRecherche}'.");
            }
        }
    
}