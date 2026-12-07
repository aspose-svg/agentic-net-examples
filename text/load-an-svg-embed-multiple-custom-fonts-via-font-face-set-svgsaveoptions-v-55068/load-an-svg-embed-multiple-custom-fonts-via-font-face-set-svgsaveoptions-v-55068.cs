// Task: Load an SVG, embed multiple custom fonts via @font-face, set SVGSaveOptions.VectorizeText to true
//       for SVGDocument.Save, and save the multi-font SVG.

using System;
using System.IO;
using System.Text;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Builder;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Paths for input SVG and output SVG
        const string inputPath = "input.svg";
        const string outputPath = "multi_font_vectorized.svg";

        // Load the existing SVG document
        using SVGDocument document = new SVGDocument(inputPath);

        // -----------------------------------------------------------------
        // Embed two custom fonts via @font-face rules inside a <style> element
        // -----------------------------------------------------------------
        // Choose fonts that are guaranteed to exist on Windows
        string fontsFolder = Environment.GetFolderPath(Environment.SpecialFolder.Fonts);
        string[] fontFiles = {
            Path.Combine(fontsFolder, "arial.ttf"),
            Path.Combine(fontsFolder, "times.ttf")
        };

        // Build the CSS text for @font-face rules
        var sb = new StringBuilder();
        sb.AppendLine("@font-face {");
        sb.AppendLine("  font-family: 'MyFont1';");
        sb.AppendLine("  src: url(data:font/truetype;base64," + Convert.ToBase64String(File.ReadAllBytes(fontFiles[0])) + ") format('truetype');");
        sb.AppendLine("}");
        sb.AppendLine("@font-face {");
        sb.AppendLine("  font-family: 'MyFont2';");
        sb.AppendLine("  src: url(data:font/truetype;base64," + Convert.ToBase64String(File.ReadAllBytes(fontFiles[1])) + ") format('truetype');");
        sb.AppendLine("}");

        // Create a <style> element and set its content
        var styleElement = document.CreateElementNS("http://www.w3.org/2000/svg", "style");
        styleElement.TextContent = sb.ToString();

        // Append the style element to the root <svg>
        document.RootElement.AppendChild(styleElement);

        // -------------------------------------------------
        // Add two text elements that use the embedded fonts
        // -------------------------------------------------
        // First text using MyFont1
        var textBuilder1 = new SVGTextElementBuilder();
        textBuilder1.X(50);
        textBuilder1.Y(80);
        textBuilder1.FontFamily("'MyFont1', Arial");
        textBuilder1.FontSize(36);
        textBuilder1.Attribute("fill", "navy");

        SVGTextElement text1 = textBuilder1.Build(document);
        text1.TextContent = "Hello Font 1";
        document.RootElement.AppendChild(text1);

        // Second text using MyFont2
        var textBuilder2 = new SVGTextElementBuilder();
        textBuilder2.X(50);
        textBuilder2.Y(150);
        textBuilder2.FontFamily("'MyFont2', \"Times New Roman\"");
        textBuilder2.FontSize(36);
        textBuilder2.Attribute("fill", "maroon");

        SVGTextElement text2 = textBuilder2.Build(document);
        text2.TextContent = "Hello Font 2";
        document.RootElement.AppendChild(text2);

        // -------------------------------------------------
        // Save the document with text vectorization enabled
        // -------------------------------------------------
        var saveOptions = new SVGSaveOptions
        {
            VectorizeText = true
        };

        document.Save(outputPath, saveOptions);

        Console.WriteLine($"Saved {outputPath}");
    }
}
