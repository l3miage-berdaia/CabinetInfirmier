<?xml version="1.0" encoding="UTF-8"?>
<xsl:stylesheet version="1.0"
                xmlns:xsl="http://www.w3.org/1999/XSL/Transform"
                xmlns:cb="http://www.univ-grenoble-alpes.fr/l3miage/medical"
                xmlns:xsi="http://www.w3.org/2001/XMLSchema-instance"
                xmlns:ac="http://www.univ-grenoble-alpes.fr/l3miage/actes">
    <xsl:output method="xml" indent="yes" encoding="UTF-8"/>
   <xsl:param name="destinedName" select="'Orouge'"/>

    <!-- Template principal correspondant à la racine du document -->
<xsl:template match="/">
    <cb:patient xmlns:xsi="http://www.w3.org/2001/XMLSchema-instance"
                xsi:schemaLocation="http://www.univ-grenoble-alpes.fr/l3miage/medical ../xsd/patient.xsd">
         <xsl:apply-templates select="//cb:patient[cb:nom=$destinedName]"/>
    </cb:patient>
</xsl:template>

    <!-- Template pour afficher les informations principales du patient -->
<xsl:template  match="cb:patient">
    <cb:nom><xsl:value-of select="cb:nom"/></cb:nom>
    <cb:prénom><xsl:value-of select="cb:prénom"/></cb:prénom>
    <cb:naissance><xsl:value-of select="cb:naissance"/></cb:naissance>
    <cb:sexe><xsl:value-of select="cb:sexe"/></cb:sexe>
    <cb:numéro><xsl:value-of select="cb:numéro"/></cb:numéro>
   <xsl:apply-templates select="cb:adresse"/>
    <xsl:apply-templates select="cb:visite"/>
    
</xsl:template>

    <!-- Template pour afficher les informations d'adresse -->
<xsl:template match="cb:adresse">
    <cb:adresse>
        <cb:étage><xsl:if test="cb:étage!=''">
            <xsl:value-of select="cb:étage"/>
        </xsl:if></cb:étage>
        <cb:numéro><xsl:value-of select="cb:numéro"/></cb:numéro>
        <cb:rue><xsl:value-of select="cb:rue"/></cb:rue>
        <cb:codePostal><xsl:value-of select="cb:codePostal"/></cb:codePostal>
        <cb:ville><xsl:value-of select="cb:ville"/></cb:ville>
    </cb:adresse>
        
</xsl:template>

    <!-- Template pour afficher les informations des visites -->
<xsl:template match="cb:visite">
    <cb:visite>
          <xsl:attribute name="date"><xsl:value-of select="@date"/></xsl:attribute>
        <cb:intervenant>
            <xsl:variable name="destinedId" select="@intervenant"/>
            <cb:nom><xsl:value-of select="//cb:infirmier[@id=$destinedId]/cb:nom"/></cb:nom>
            <cb:prénom><xsl:value-of select="//cb:infirmier[@id=$destinedId]/cb:prénom"/></cb:prénom>
        </cb:intervenant>
        <xsl:apply-templates select="cb:acte"/>
    </cb:visite>
</xsl:template>

    <!-- Template pour afficher les informations des actes -->
<xsl:template match="cb:acte">
    <xsl:variable name="idacte" select="@id"/>
    <xsl:variable name="actes" select="document('../xml/actes.xml')/ac:ngap/ac:actes/ac:acte[@id=$idacte]"/>
    <cb:acte><xsl:value-of select="$actes"/></cb:acte>
</xsl:template>
</xsl:stylesheet>
