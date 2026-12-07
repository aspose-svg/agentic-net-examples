// Task: Load an SVG, read the OuterHTML of the root <svg> element, embed it into an HTML template, and save.

using System;
using System.IO;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // Path to the source SVG file (present in the working directory)
        const string inputSvgPath = "input.svg";

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(inputSvgPath))
        {
            // Get the markup of the root <svg> element, including its children
            string svgMarkup = document.DocumentElement.OuterHTML;

            // Simple HTML template with a placeholder for the SVG markup
            string htmlTemplate = @"<!DOCTYPE html>
<html>
<head>
    <meta charset=""UTF-8"">
    <title>Embedded SVG</title>
</head>
<body>
{0}
</body>
</html>";

            // Embed the SVG markup into the template
            string finalHtml = string.Format(htmlTemplate, svgMarkup);

            // Save the resulting HTML file
            const string outputHtmlPath = "output.html";
            File.WriteAllText(outputHtmlPath, finalHtml);

            Console.WriteLine("Saved output.html");
        }
    }
}
