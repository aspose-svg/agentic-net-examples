// Task: Load an SVG, create a text element with rotation transform, set SVGSaveOptions.VectorizeText to true
//       for SVGDocument.Save, and save the rotated SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Saving;

class Program
{
    static void Main()
    {
        // Load the source SVG file (must exist in the working directory)
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Create a new <text> element
            SVGTextElement textElement = (SVGTextElement)document.CreateElementNS("http://www.w3.org/2000/svg", "text");

            // Basic attributes
            textElement.SetAttribute("id", "rotatedText");
            textElement.SetAttribute("x", "200");          // X position
            textElement.SetAttribute("y", "150");          // Y position
            textElement.SetAttribute("font-size", "24");   // Font size
            textElement.SetAttribute("fill", "black");     // Text colour

            // Apply a rotation transform (45° around the point (200,150))
            textElement.SetAttribute("transform", "rotate(45,200,150)");

            // Set the displayed text
            textElement.TextContent = "Rotated Text";

            // Append the new text element to the root <svg> element
            document.RootElement.AppendChild(textElement);

            // Configure save options to vectorize text elements
            SVGSaveOptions saveOptions = new SVGSaveOptions
            {
                VectorizeText = true
            };

            // Save the modified SVG
            string outputPath = "rotated.svg";
            document.Save(outputPath, saveOptions);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
