var AMIVAL = 3.15;
var AISVAL = 2.65;
var DIVAL = 10.0;

var totalFacture = 0.0;

// Fonction pour ouvrir une fenêtre contenant la facture d'un patient
function openFacture(prenom, nom, actes) {
    var width = 500;
    var height = 300;
    var left, top;

    // Calcul de la position au centre de l'écran
    if (window.innerWidth) {
        left = (window.innerWidth - width) / 2;
        top = (window.innerHeight - height) / 2;
    } else {
        left = (document.body.clientWidth - width) / 2;
        top = (document.body.clientHeight - height) / 2;
    }
    // Création et ouverture d'une nouvelle fenêtre pour afficher la facture
    var factureWindow = window.open('', 'facture', 'menubar=yes,scrollbars=yes,top=' + top + ',left=' + left + ',width=' + width + ',height=' + height);
    var factureText = afficherFacture(prenom,nom,actes);
    console.log(factureText);
    factureWindow.document.write(factureText);
}

// Fonction pour générer le contenu de la facture
function afficherFacture(prenom, nom, actes) {
    totalFacture = 0.0;
    var text = "<html>\n";
    text +=
        "    <head>\n\
        <title>Facture</title>\n\
        <link rel='stylesheet' type='text/css' href='../css/buttonScript.css'/>\n\
     </head>\n\
     <body>\n";
    text += "Facture pour " + prenom + " " + nom + "<br/>";


    // Recherche de l'adresse du patient dans le fichier XML
    var xmlDoc = loadXMLDoc("../xml/cabinet.xml");
    var patients = xmlDoc.getElementsByTagName("patient");
    var i = 0;
    var found = false;
    // Parcours des patients pour trouver le patient correspondant
    while ((i < patients.length) && (!found)) {
        var patient = patients[i];
        var localNom = patient.getElementsByTagName("nom")[0].childNodes[0].nodeValue;
        var localPrenom = patient.getElementsByTagName("prénom")[0].childNodes[0].nodeValue;
        if ((nom === localNom) && (prenom === localPrenom)) {
            found = true;
        } else {
            i++;
        }
    }

     // Si le patient est trouvé, afficher ses informations
    if (found) {
        text+="<div class='details'>";
        text += "Adresse: ";
        // On récupère l'adresse du patient
        var adresse;
        adresse=patient.getElementsByTagName("adresse")[0]
        text += adresseToText(adresse);
        text += "<br/>";
        var nSS = patient.getElementsByTagName("numéro")[0].childNodes[0].nodeValue;
        text += "Numéro de sécurité sociale: " + nSS + "\n";
    }
    text += "<br/>";


    // Tableau récapitulatif des Actes et de leur tarif
    text += "<table border='1'  bgcolor='#CCCCCC'>";
    text += "<tr>";
    text += "<td> Type </td> <td> Clé </td> <td> Intitulé </td> <td> Coef </td> <td> Tarif </td>";
    text += "</tr>";

    var acteIds = actes.split(" ");
    for (var j = 0; j < acteIds.length; j++) {
        text += "<tr>";
        var acteId = acteIds[j];
        text += acteTable(acteId);
        text += "</tr>";
    }

    text += "<tr><td colspan='4'>Total</td><td>" + totalFacture + "</td></tr>\n";

    text += "</table>";


    text +=
        "    </body>\n\
</html>\n";

    return text;
}

// Mise en forme d'un noeud adresse pour affichage en html
function adresseToText(adresse) {
    var str = "";
    var etageElt = adresse.getElementsByTagName("étage")[0];
    if (etageElt) { // Vérifie si l'élément existe
        var etage = etageElt.childNodes[0].nodeValue; // Accède à la valeur si l'élément existe
        str += "Etage " + etage + " - ";
    }
    var numeroElt=adresse.getElementsByTagName("numéro")[0];
    if(numeroElt){
        var numero= numeroElt.childNodes[0].nodeValue;
        str+="Numéro "+numero+"- ";
    }
    
    str +=" "+ adresse.getElementsByTagName("rue")[0].childNodes[0].nodeValue;
    str += "code Postal  : "+adresse.getElementsByTagName("codePostal")[0].childNodes[0].nodeValue;
    str += "Ville :"+adresse.getElementsByTagName("ville")[0].childNodes[0].nodeValue;
    return str;
}




// Génération d'un tableau des actes
function acteTable(acteId) {

    // Parcours des actes et affichage dans le tableau
    var str = "";
    var xmlDoc = loadXMLDoc("../xml/actes.xml");
    // Affichage du total de la facture
    if (!xmlDoc) {
        console.error("Erreur de chargement du fichier XML.");
        return "<td colspan='5'>Erreur : Impossible de charger le fichier XML.</td>";
    }

    var actes = xmlDoc.getElementsByTagName("acte");

    if (actes.length === 0) {
        console.error("Le fichier XML ne contient aucun acte.");
        return "<td colspan='5'>Erreur : Aucun acte trouvé dans le fichier XML.</td>";
    }

    var cle = "", coef = 0, typeId = "", type = "", intitule = "";
    var tarif = 0.0;
    var found = false;

    for (var i = 0; i < actes.length && !found; i++) {
        var acte = actes[i];
        var localacte = acte.getAttribute("id").trim();

        console.log("acteId recherché :", acteId.trim());
        console.log("acteId actuel :", localacte);

        if (acteId.trim() === localacte) {
            found = true;
            console.log("Acte trouvé :", localacte);

            cle = acte.getAttribute("clé").trim();
            coef = parseFloat(acte.getAttribute("coef"));
            intitule = acte.textContent.trim();
            typeId = acte.getAttribute("type").trim();

            var types = xmlDoc.getElementsByTagName("type");
            for (var j = 0; j < types.length; j++) {
                if (types[j].getAttribute("id").trim() === typeId) {
                    type = types[j].textContent.trim();
                    break;
                }
            }

            if (cle === 'AMI') {
                tarif = AMIVAL * coef;
            } else if (cle === 'AIS') {
                tarif = AISVAL * coef;
            } else if (cle === 'DI') {
                tarif = DIVAL * coef;
            }
            console.log("Clé :", cle, "Coef :", coef, "Tarif :", tarif);
        }
    }

    if (found) {
        str += "<td>" + cle + "</td>";
        str += "<td>" + acteId + "</td>";
        str += "<td>" + intitule + "</td>";
        str += "<td>" + coef + "</td>";
        str += "<td>" + tarif.toFixed(2) + "</td>";
        totalFacture += tarif;
    } else {
        console.log("Acte non trouvé pour l'ID :", acteId);
        str += "<td colspan='5'>Acte non trouvé pour l'ID : " + acteId + "</td>";
    }

    return str;
}


// Fonction qui charge un document XML
function loadXMLDoc(docName) {
    var xmlhttp;
    if (window.XMLHttpRequest) {// code for IE7+, Firefox, Chrome, Opera, Safari
        xmlhttp = new XMLHttpRequest();
    } else {// code for IE6, IE5
        xmlhttp = new ActiveXObject("Microsoft.XMLHTTP");
    }

    xmlhttp.open("GET", docName, false);
    xmlhttp.send();
    xmlDoc = xmlhttp.responseXML;

    return xmlDoc;
}
