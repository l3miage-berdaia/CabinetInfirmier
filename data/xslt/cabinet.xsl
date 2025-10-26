<?xml version="1.0" encoding="UTF-8"?>
<xsl:stylesheet version="1.0"
                xmlns:xsl="http://www.w3.org/1999/XSL/Transform"
                xmlns:cb="http://www.univ-grenoble-alpes.fr/l3miage/medical"
                xmlns:ac="http://www.univ-grenoble-alpes.fr/l3miage/actes">
    <xsl:output method="html" indent="yes" encoding="UTF-8"/>

    <!-- Paramètre permettant de cibler un infirmier spécifique par son ID -->
    <xsl:param name="destinedId" select="001"/>
    
    <!-- Variable comptant le nombre de visites pour un infirmier spécifique -->
    <xsl:variable name="patientcount" select="count(//cb:patient/cb:visite[@intervenant=$destinedId])"/>
   
    <xsl:variable name="actes" select="document('../xml/actes.xml')/ac:ngap"/>
    
    <!-- Template correspondant à l'élément racine du document -->
    <xsl:template match="/">
        <html>
            <head>
                <title>Page de l'infirmiére</title>
                <script type="text/javascript" src="../js/buttonScript.js"/>
                <link rel="stylesheet" type="text/css" href="../css/infirmierPage.css"/>
            </head>
            <body>
                <xsl:apply-templates select="//cb:infirmiers/cb:infirmier[@id=$destinedId]"/>
                <xsl:apply-templates select="//cb:patients/cb:patient[cb:visite[@intervenant=$destinedId]]"/>
            </body>
        </html>
    </xsl:template>

    <!-- Template pour afficher les informations d'un infirmier -->
    <xsl:template match="cb:infirmier">
        Bonjour <xsl:value-of select="cb:nom"/>
        <br/>
        <p>Aujourd'hui,vous avez   <xsl:value-of select="$patientcount"/> patients.</p>
        <br/>
    </xsl:template>

    <!-- Template pour afficher les informations d'un patient -->
    <xsl:template match="cb:patient">
        <div class="patient-info">
            <h2>Patient :<xsl:value-of select="cb:nom"/><xsl:text> </xsl:text><xsl:value-of select="cb:prénom"/></h2>
            <p>Adresse
                <span class="adresse">
                    <xsl:if test="cb:adresse/cb:étage!=''">
                        <xsl:value-of select="concat(cb:adresse/cb:étage,' - ')"/>
                    </xsl:if>
                    <xsl:if test="cb:adresse/cb:numéro!=''">
                        <xsl:value-of select="concat(cb:adresse/cb:numéro,' - ')"/>
                    </xsl:if>
                    <xsl:value-of select="concat(cb:adresse/cb:rue,' ',cb:adresse/cb:codePostal,' ',cb:adresse/cb:ville)"/>
                </span>
                
               </p>
                <xsl:apply-templates select="cb:visite"/>
        </div>
    </xsl:template>

    <!-- Template pour afficher les détails d'une visite -->
    <xsl:template match="cb:visite">
        <p>la Visite à éffectuer à la date <xsl:value-of select="@date"/></p>
        <xsl:apply-templates select="cb:acte"/>
    </xsl:template>

    <!-- Template pour afficher les informations d'un acte -->
    <xsl:template match="cb:acte">
        <xsl:variable name="prenompatient" select="../../cb:prénom"/>
        <xsl:variable name="nompatient" select="../../cb:nom"/>
        <xsl:variable name="idacte" select="@id"/>
        <xsl:variable name="acteDescription" select="$actes/ac:actes/ac:acte[@id=$idacte]"/>

        <!-- Si une description de l'acte est trouvée, afficher un bouton de facture -->
        <xsl:if test="$acteDescription">
            <button type="button">
                <xsl:attribute name="onclick">
                    openFacture('<xsl:value-of select="$prenompatient"/>','<xsl:value-of select="$nompatient"/>','<xsl:value-of select="$idacte"/>')
                </xsl:attribute>
                Facture
            </button>
        </xsl:if>
        <!-- Si aucune description de l'acte n'est trouvée, afficher un message d'erreur -->
        <xsl:if test="not($acteDescription)">
        <p>acte non trouver :<xsl:value-of select="$idacte"/></p>
    </xsl:if>
        
    </xsl:template>
</xsl:stylesheet>