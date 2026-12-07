// Task: Load an SVG, add a style element whose TextContent contains an @font-face rule referencing a local
//       TrueType font, apply that font to visible text, and save SVG.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // ---------- Prepare a TrueType font ----------
        // Copy a system font (e.g., arial.ttf) to the working folder.
        string fontsFolder = Environment.GetFolderPath(Environment.SpecialFolder.Fonts);
        string sourceFontPath = Path.Combine(fontsFolder, "arial.ttf");
        string localFontPath = "arial.ttf";

        if (!File.Exists(sourceFontPath))
            throw new FileNotFoundException("System font not found.", sourceFontPath);

        // Overwrite if the file already exists.
        File.Copy(sourceFontPath, localFontPath, true);

        // Read the font bytes and encode them as Base64 for a data: URI.
        byte[] fontBytes = File.ReadAllBytes(localFontPath);
        string fontBase64 = Convert.ToBase64String(fontBytes);

        // ---------- Build CSS with @font-face ----------
        const string fontFamilyName = "MyFont";
        string css = $@"
@font-face {{
    font-family: '{fontFamilyName}';
    src: url('data:font/truetype;base64,{fontBase64}') format('truetype');
}}
text {{
    font-family: '{fontFamilyName}' !important;
    fill: navy;
    font-size: 24px;
}}";

        // ---------- Load the SVG document ----------
        // Using the provided text.svg which already contains visible <text> elements.
        using (SVGDocument document = new SVGDocument("text.svg"))
        {
            // ---------- Insert a <style> element with the CSS ----------
            const string SvgNamespace = "http://www.w3.org/2000/svg";
            Element styleElement = document.CreateElementNS(SvgNamespace, "style");
            styleElement.SetAttribute("type", "text/css");
            styleElement.TextContent = css;
            document.RootElement.AppendChild(styleElement);

            // Optional: remove any inline style attributes that could override the CSS rule.
            foreach (Element txt in document.QuerySelectorAll("text"))
                txt.RemoveAttribute("style");

            // ---------- Save the modified SVG ----------
            const string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
