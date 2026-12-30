Imports System.Text.RegularExpressions

Friend Module Colorizers

    Public Sub ApplyColorization(rtb As RichTextBox, extension As String)

        Select Case extension.ToLower()
            Case ".json" : ColorizeJSON(rtb)
            Case ".xml" : ColorizeXML(rtb)
            Case ".ini" : ColorizeINI(rtb)
            Case ".xaml" : ColorizeXML(rtb)
            Case ".csv" : ColorizeCSV(rtb)
            Case ".html", ".htm" : ColorizeHTML(rtb)
            Case ".css" : ColorizeCSS(rtb)
            Case ".toml" : ColorizeToml(rtb.Lines, rtb)
            Case ".yaml", ".yml" : ColorizeYAML(rtb)
            Case ".sql" : ColorizeSQL(rtb)
            Case ".md", ".markdown" : ColorizeMarkdown(rtb)
            Case ".cs" : ColorizeCSharp(rtb)
            Case ".vb" : ColorizeVB(rtb)
            Case ".py" : ColorizePython(rtb)
            Case Else
                Exit Select
        End Select

    End Sub

    Public Sub ColorizeJSON(rtb As RichTextBox)
        ' Ton code JSON ici, en remplaçant ViewerBox par rtb
        ' --- Réinitialisation complète ---
        rtb.SelectAll()
        rtb.SelectionColor = Color.Black
        rtb.SelectionFont = rtb.Font
        rtb.Select(0, 0)

        ' --- 1. Clés JSON : "clé":
        ApplyColor(rtb, New Regex("""([^""]+)""(?=\s*:)"), Color.RoyalBlue)

        ' --- 2. Chaînes (valeurs) : "valeur" (multilignes)
        ApplyColor(rtb, New Regex(":\s*""(.*?)""", RegexOptions.Singleline), Color.Red)

        ' --- 2b. URLs dans les valeurs JSON ---
        ApplyColor(rtb, New Regex("https?://[^\s""']+"), Color.Blue)

        ' --- Soulignement des URLs ---
        Dim urlRegex As New Regex("https?://[^\s""']+")
        For Each m As Match In urlRegex.Matches(rtb.Text)
            rtb.Select(m.Index, m.Length)
            rtb.SelectionColor = Color.Blue
            rtb.SelectionFont = New Drawing.Font(rtb.Font, FontStyle.Underline)
        Next

        ' --- 3. Nombres
        ApplyColor(rtb, New Regex("(?<=:\s*)(-?\d+(\.\d+)?)(?=[,\}\]

])"), Color.DarkGreen)

        ' --- 4. Booléens et null
        ApplyColor(rtb, New Regex("(?<=:\s*)(true|false|null)(?=[,\}\]

])"), Color.Purple)

        ' --- 5. Accolades et crochets
        ApplyColor(rtb, New Regex("[\{\}

\[\]

]"), Color.DimGray)

        ' --- 6. Deux-points et virgules
        ApplyColor(rtb, New Regex("[:,]"), Color.Gray)

        rtb.Select(0, 0)
    End Sub

    Public Sub ApplyColor(rtb As RichTextBox, regex As Regex, couleur As Color)

        For Each m As Match In regex.Matches(rtb.Text)
            rtb.Select(m.Index, m.Length)
            rtb.SelectionColor = couleur
        Next

    End Sub

    Public Sub ColorizeXML(rtb As RichTextBox)

        ' --- Réinitialisation ---
        rtb.SelectAll()
        rtb.SelectionColor = Color.Black
        rtb.SelectionFont = rtb.Font
        rtb.Select(0, 0)

        ' Balises <tag> ou </tag>
        ApplyColor(rtb, New Regex("</?[^>]+>"), Color.RoyalBlue)

        ' Attributs name=
        ApplyColor(rtb, New Regex("\b\w+(?=\=)"), Color.Purple)

        ' Valeurs d'attributs "value"
        ApplyColor(rtb, New Regex("""[^""]*"""), Color.Brown)

        ' Entités &amp; &lt; etc.
        ApplyColor(rtb, New Regex("&\w+;"), Color.DarkGreen)

        ' Commentaires <!-- ... -->
        ApplyColor(rtb, New Regex("<!--[\s\S]*?-->"), Color.Gray)

        rtb.Select(0, 0)

    End Sub

    Public Sub ColorizeINI(rtb As RichTextBox)

        ' --- Réinitialisation ---
        rtb.SelectAll()
        rtb.SelectionColor = Color.Black
        rtb.SelectionFont = rtb.Font
        rtb.Select(0, 0)

        ' Sections [Section]
        ApplyColor(rtb, New Regex("^\s*

\[[^\]

]+\]

", RegexOptions.Multiline), Color.RoyalBlue)

        ' Commentaires ; ou #
        ApplyColor(rtb, New Regex("[;#].*$", RegexOptions.Multiline), Color.DarkGreen)

        ' Clés avant le =
        ApplyColor(rtb, New Regex("^\s*[\w\.-]+(?=\s*=)", RegexOptions.Multiline), Color.Purple)

        ' Valeurs entre guillemets
        ApplyColor(rtb, New Regex("""[^""]*"""), Color.Brown)

        ' Symbole =
        ApplyColor(rtb, New Regex("="), Color.Gray)

        rtb.Select(0, 0)

    End Sub

    Public Sub ColorizeHTML(rtb As RichTextBox)

        ' --- Réinitialisation ---
        rtb.SelectAll()
        rtb.SelectionColor = Color.Black
        rtb.SelectionFont = rtb.Font
        rtb.Select(0, 0)

        ' --- 1. Balises HTML <tag> ou </tag>
        ApplyColor(rtb, New Regex("</?[^>]+>"), Color.RoyalBlue)

        ' --- 2. Attributs name=
        ApplyColor(rtb, New Regex("\b[\w:-]+(?=\=)"), Color.Purple)

        ' --- 3. Valeurs d'attributs "value"
        ApplyColor(rtb, New Regex("""[^""]*"""), Color.Brown)

        ' --- 4. Entités HTML : &amp; &lt; &gt; etc.
        ApplyColor(rtb, New Regex("&\w+;"), Color.DarkGreen)

        ' --- 5. Commentaires <!-- ... -->
        ApplyColor(rtb, New Regex("<!--[\s\S]*?-->"), Color.Gray)

        rtb.Select(0, 0)

    End Sub

    Public Sub ColorizeCSS(rtb As RichTextBox)

        ' --- Réinitialisation ---
        rtb.SelectAll()
        rtb.SelectionColor = Color.Black
        rtb.SelectionFont = rtb.Font
        rtb.Select(0, 0)

        ' --- 1. Sélecteurs (avant les { )
        ApplyColor(rtb, New Regex("^[^{]+(?=\{)", RegexOptions.Multiline), Color.RoyalBlue)

        ' --- 2. Propriétés (avant les : )
        ApplyColor(rtb, New Regex("(?<=\{)[^:]+(?=:)", RegexOptions.Multiline), Color.Purple)

        ' --- 3. Valeurs (après : jusqu'à ; )
        ApplyColor(rtb, New Regex("(?<=:)[^;]+(?=;)", RegexOptions.Multiline), Color.Brown)

        ' --- 4. Nombres + unités (px, em, %, rem…)
        ApplyColor(rtb, New Regex("\b\d+(\.\d+)?(px|em|rem|vh|vw|%)\b"), Color.DarkGreen)

        ' --- 5. Couleurs hexadécimales (#fff, #aabbcc)
        ApplyColor(rtb, New Regex("#[0-9a-fA-F]{3,6}\b"), Color.DarkCyan)

        ' --- 6. Commentaires /* ... */
        ApplyColor(rtb, New Regex("/\*[\s\S]*?\*/"), Color.Gray)

        ' --- 7. Accolades { }
        ApplyColor(rtb, New Regex("[\{\}]"), Color.DimGray)

        rtb.Select(0, 0)

    End Sub

    Public Sub ColorizeCSV(rtb As RichTextBox)

        ' --- Réinitialisation ---
        rtb.SelectAll()
        rtb.SelectionColor = Color.Black
        rtb.SelectionFont = rtb.Font
        rtb.Select(0, 0)

        ' --- 1. Séparateurs (virgules, points-virgules, tabulations)
        ApplyColor(rtb, New Regex("[,;]"), Color.Gray)

        ' --- 2. Valeurs entre guillemets "..."
        ApplyColor(rtb, New Regex("""[^""]*"""), Color.Brown)

        ' --- 3. Nombres
        ApplyColor(rtb, New Regex("\b\d+(\.\d+)?\b"), Color.DarkGreen)

        ' --- 4. URLs éventuelles
        ApplyColor(rtb, New Regex("https?://[^\s""']+"), Color.Blue)

        ' --- 5. Mots alphabétiques (colonnes texte)
        ApplyColor(rtb, New Regex("\b[A-Za-zÀ-ÿ_]+\b"), Color.RoyalBlue)

        rtb.Select(0, 0)

    End Sub

    Public Sub ColorizeYAML(rtb As RichTextBox)

        ' --- Réinitialisation ---
        rtb.SelectAll()
        rtb.SelectionColor = Color.Black
        rtb.SelectionFont = rtb.Font
        rtb.Select(0, 0)

        ' --- 1. Commentaires (# ...)
        ApplyColor(rtb, New Regex("#.*$", RegexOptions.Multiline), Color.DarkGreen)

        ' --- 2. Clés (avant les :)
        ApplyColor(rtb, New Regex("^\s*[\w\-]+(?=\s*:)", RegexOptions.Multiline), Color.RoyalBlue)

        ' --- 3. Valeurs scalaires après :
        ApplyColor(rtb, New Regex("(?<=:\s)[^\n#]+"), Color.Brown)

        ' --- 4. Chaînes "..." ou '...'
        ApplyColor(rtb, New Regex("""[^""]*"""), Color.IndianRed)
        ApplyColor(rtb, New Regex("'[^']*'"), Color.IndianRed)

        ' --- 5. Booléens
        ApplyColor(rtb, New Regex("\b(true|false|yes|no|on|off)\b", RegexOptions.IgnoreCase), Color.Purple)

        ' --- 6. Nombres
        ApplyColor(rtb, New Regex("\b\d+(\.\d+)?\b"), Color.DarkCyan)

        ' --- 7. Listes YAML (- item)
        ApplyColor(rtb, New Regex("^\s*-\s+", RegexOptions.Multiline), Color.Gray)

        ' --- 8. Dates YAML (ISO 8601)
        ApplyColor(rtb, New Regex("\b\d{4}-\d{2}-\d{2}(T\d{2}:\d{2}:\d{2}(Z|[+-]\d{2}:\d{2})?)?\b"), Color.DarkOrange)

        rtb.Select(0, 0)

    End Sub

    Public Sub ColorizeSQL(rtb As RichTextBox)

        ' --- Réinitialisation ---
        rtb.SelectAll()
        rtb.SelectionColor = Color.Black
        rtb.SelectionFont = rtb.Font
        rtb.Select(0, 0)

        ' --- 1. Mots-clés SQL (SELECT, FROM, WHERE, etc.)
        ApplyColor(rtb,
        New Regex("\b(SELECT|FROM|WHERE|AND|OR|INSERT|INTO|VALUES|UPDATE|SET|DELETE|JOIN|LEFT|RIGHT|INNER|OUTER|ON|GROUP|BY|ORDER|ASC|DESC|LIMIT|OFFSET|CREATE|TABLE|PRIMARY|KEY|FOREIGN|NOT|NULL|DROP|ALTER|ADD)\b",
        RegexOptions.IgnoreCase),
        Color.RoyalBlue)

        ' --- 2. Chaînes '...'
        ApplyColor(rtb, New Regex("'[^']*'"), Color.Brown)

        ' --- 3. Nombres
        ApplyColor(rtb, New Regex("\b\d+(\.\d+)?\b"), Color.DarkCyan)

        ' --- 4. Commentaires -- ...
        ApplyColor(rtb, New Regex("--.*$", RegexOptions.Multiline), Color.DarkGreen)

        ' --- 5. Commentaires /* ... */
        ApplyColor(rtb, New Regex("/\*[\s\S]*?\*/"), Color.DarkGreen)

        ' --- 6. Opérateurs (=, <>, >, <, >=, <=)
        ApplyColor(rtb, New Regex("(=|<>|>=|<=|>|<)"), Color.Gray)

        rtb.Select(0, 0)

    End Sub

    Public Sub ColorizeMarkdown(rtb As RichTextBox)

        ' --- Réinitialisation ---
        rtb.SelectAll()
        rtb.SelectionColor = Color.Black
        rtb.SelectionFont = rtb.Font
        rtb.Select(0, 0)

        ' --- 1. Titres (#, ##, ###)
        ApplyColor(rtb, New Regex("^#{1,6} .*$", RegexOptions.Multiline), Color.RoyalBlue)

        ' --- 2. Gras **texte**
        ApplyColor(rtb, New Regex("\*\*[^*]+\*\*"), Color.Brown)

        ' --- 3. Italique *texte*
        ApplyColor(rtb, New Regex("\*[^*]+\*"), Color.IndianRed)

        ' --- 4. Liens [texte](url)
        ApplyColor(rtb, New Regex("

\[[^\]

]+\]

\([^)]+\)"), Color.Blue)

        ' --- 5. Code inline `code`
        ApplyColor(rtb, New Regex("`[^`]+`"), Color.DarkCyan)

        ' --- 6. Blocs de code ```...```
        ApplyColor(rtb, New Regex("```[\s\S]*?```"), Color.Gray)

        ' --- 7. Listes - item ou * item
        ApplyColor(rtb, New Regex("^\s*[-*]\s+", RegexOptions.Multiline), Color.Purple)

        ' --- 8. Citations > ...
        ApplyColor(rtb, New Regex("^>\s+.*$", RegexOptions.Multiline), Color.DarkGreen)

        rtb.Select(0, 0)

    End Sub

    Public Sub ColorizeCSharp(rtb As RichTextBox)

        ' Réinitialisation
        rtb.SelectAll()
        rtb.SelectionColor = Color.Black
        rtb.SelectionFont = rtb.Font
        rtb.Select(0, 0)

        ' 1. Mots-clés C#
        ApplyColor(rtb,
        New Regex("\b(class|public|private|protected|static|void|int|string|bool|var|new|return|if|else|for|foreach|while|switch|case|break|continue|using|namespace|try|catch|finally|throw)\b"),
        Color.RoyalBlue)

        ' 2. Chaînes "..."
        ApplyColor(rtb, New Regex("""[^""]*"""), Color.Brown)

        ' 3. Caractères 'c'
        ApplyColor(rtb, New Regex("'[^']'"), Color.IndianRed)

        ' 4. Nombres
        ApplyColor(rtb, New Regex("\b\d+(\.\d+)?\b"), Color.DarkCyan)

        ' 5. Commentaires // ...
        ApplyColor(rtb, New Regex("//.*$", RegexOptions.Multiline), Color.DarkGreen)

        ' 6. Commentaires /* ... */
        ApplyColor(rtb, New Regex("/\*[\s\S]*?\*/"), Color.DarkGreen)

        rtb.Select(0, 0)

    End Sub

    Public Sub ColorizeVB(rtb As RichTextBox)

        ' Réinitialisation
        rtb.SelectAll()
        rtb.SelectionColor = Color.Black
        rtb.SelectionFont = rtb.Font
        rtb.Select(0, 0)

        ' 1. Mots-clés VB.NET
        ApplyColor(rtb,
        New Regex("\b(Class|Public|Private|Protected|Friend|Module|Sub|Function|End|If|Then|Else|ElseIf|For|Each|While|Do|Loop|Return|Dim|As|New|Try|Catch|Finally|Throw|Imports|Namespace|Inherits|Overrides)\b",
        RegexOptions.IgnoreCase),
        Color.RoyalBlue)

        ' 2. Chaînes "..."
        ApplyColor(rtb, New Regex("""[^""]*"""), Color.Brown)

        ' 3. Nombres
        ApplyColor(rtb, New Regex("\b\d+(\.\d+)?\b"), Color.DarkCyan)

        ' 4. Commentaires '
        ApplyColor(rtb, New Regex("'.*$", RegexOptions.Multiline), Color.DarkGreen)

        rtb.Select(0, 0)

    End Sub

    Public Sub ColorizePython(rtb As RichTextBox)

        ' Réinitialisation
        rtb.SelectAll()
        rtb.SelectionColor = Color.Black
        rtb.SelectionFont = rtb.Font
        rtb.Select(0, 0)

        ' 1. Mots-clés Python
        ApplyColor(rtb,
        New Regex("\b(def|class|import|from|as|return|if|elif|else|for|while|try|except|finally|with|lambda|yield|True|False|None|in|is|not|and|or)\b"),
        Color.RoyalBlue)

        ' 2. Chaînes "..." ou '...'
        ApplyColor(rtb, New Regex("""[^""]*"""), Color.Brown)
        ApplyColor(rtb, New Regex("'[^']*'"), Color.Brown)

        ' 3. Chaînes multilignes """..."""
        ApplyColor(rtb, New Regex("""""[\s\S]*?"""""""), Color.IndianRed)

        ' 4. Nombres
        ApplyColor(rtb, New Regex("\b\d+(\.\d+)?\b"), Color.DarkCyan)

        ' 5. Commentaires # ...
        ApplyColor(rtb, New Regex("#.*$", RegexOptions.Multiline), Color.DarkGreen)

        rtb.Select(0, 0)

    End Sub

End Module