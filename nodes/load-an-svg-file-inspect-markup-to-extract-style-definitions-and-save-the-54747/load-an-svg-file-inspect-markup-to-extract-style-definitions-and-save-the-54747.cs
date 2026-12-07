// Task: Load an SVG file, inspect markup to extract style definitions, and save the CSS as a separate file.

using System;
using System.IO;
using System.Text;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Path to the source SVG file (present in the working directory)
        const string inputFile = "input.svg";

        // Path for the extracted CSS file
        const string outputFile = "styles.css";

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(inputFile))
        {
            // Select all <style> elements in the document
            var styleElements = document.QuerySelectorAll("style");

            var sb = new StringBuilder();

            // Concatenate the CSS text from each <style> element
            foreach (Element style in styleElements)
            {
                // InnerHTML contains the CSS rules inside the <style> tag
                sb.AppendLine(style.InnerHTML.Trim());
            }

            // Write the collected CSS to a separate file
            File.WriteAllText(outputFile, sb.ToString());
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
