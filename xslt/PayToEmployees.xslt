<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">

  <xsl:output method="xml" version="1.0" encoding="utf-8" indent="yes"/>

  <xsl:key name="itemsByEmployee" match="item" use="concat(@name, '|', @surname)"/>

  <xsl:template match="/Pay">
    <Employees>
      <xsl:for-each select=".//item[generate-id() = generate-id(key('itemsByEmployee', concat(@name, '|', @surname))[1])]">
        <xsl:sort select="@surname"/>
        <xsl:sort select="@name"/>
        <Employee name="{@name}" surname="{@surname}">
          <xsl:for-each select="key('itemsByEmployee', concat(@name, '|', @surname))">
            <salary amount="{@amount}" mount="{@mount}"/>
          </xsl:for-each>
        </Employee>
      </xsl:for-each>
    </Employees>
  </xsl:template>

</xsl:stylesheet>
