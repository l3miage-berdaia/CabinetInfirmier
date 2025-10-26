<?xml version="1.0" encoding="UTF-8"?>
<xsl:stylesheet version="1.0"
                xmlns:xsl="http://www.w3.org/1999/XSL/Transform"
                xmlns:cb="http://www.univ-grenoble-alpes.fr/l3miage/medical"
                xmlns:ac="http://www.univ-grenoble-alpes.fr/l3miage/actes">
    <xsl:output method="html" indent="yes" encoding="UTF-8"/>
    
    <xsl:template match="/">
        <html>
            <head>
                <title>Fichier Patient</title>
                <link rel="stylesheet" type="text/css" href="../css/pagePatient.css"/>
            </head>
            <body>
                    <h2>Inforamtion des Patients</h2>
                <xsl:apply-templates select="//cb:patient"/>
            </body>
        </html>
    </xsl:template>

    <!-- Template pour afficher les informations de chaque patient -->
    <xsl:template match="cb:patient">
        <ul>
            <li> <b>Nom: </b><xsl:value-of select="cb:nom"/></li>
            <li><b>Prénom: </b>  <xsl:value-of select="cb:prénom"/></li>
            <li> <b>Sexe: </b> <xsl:value-of select="cb:sexe"/></li>
            <li> <b>Date de Naissance: </b> <xsl:value-of select="cb:naissance"/></li>
            <li> <b>N° Sécurité Sociale </b> <xsl:value-of select="cb:numéro"/></li>
            <li> <b>Adresse :</b>
                <span class="address">
                    <!-- Afficher l'étage si existe -->
                    <xsl:if test="cb:adresse/cb:étage!=''">
                        <xsl:value-of select="concat(cb:adresse/cb:étage,' - ')"/>
                    </xsl:if>
                    <!-- Afficher numéro si existe -->
                    <xsl:if test="cb:adresse/cb:numéro!=''">
                        <xsl:value-of select="concat(cb:adresse/cb:numéro,' - ')"/>
                    </xsl:if>
               
                <xsl:value-of select="cb:adresse/cb:rue" />,
                <xsl:value-of select="cb:adresse/cb:codePostal" />,
                <xsl:value-of select="cb:adresse/cb:ville" />,
                </span>
            </li>
        </ul>

        <h2>Visites</h2>
        <table border="1">
            <tr>
                <th> Date Visite</th>
                <th> Soins à éffectuer</th>
                <th> Intervenant nom</th>
                <th> Intervenant prénom</th>
            </tr>
            <xsl:apply-templates select="//cb:visite"/>
        </table>
    </xsl:template>

    <!-- Template pour afficher les informations de chaque visite -->
    <xsl:template match="cb:visite">
       <tr><td> <xsl:value-of select="@date"/></td>
        <td> <xsl:value-of select="cb:acte"/></td>
        <td> <xsl:value-of select="cb:intervenant/cb:nom"/></td>
        <td> <xsl:value-of select="cb:intervenant/cb:prénom"/></td>
       </tr>
    </xsl:template>
</xsl:stylesheet>