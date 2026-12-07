// Task: Load SVG, replace inline style color definitions using GetAttribute and SetAttribute, then save the
//       updated SVG.

// Program.cs
using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Input and output file names (relative to the working directory)
        const string inputFile = "input.svg";
        const string outputFile = "output.svg";

        // Load the SVG document from the input file
        using (SVGDocument document = new SVGDocument(inputFile))
        {
            // Iterate over every element in the SVG
            foreach (Element element in document.QuerySelectorAll("*"))
            {
                // Get the inline style attribute, if any
                string style = element.GetAttribute("style");
                if (string.IsNullOrWhiteSpace(style))
                    continue; // No inline style on this element

                // Replace the color name "grey" with "red" (case‑insensitive)
                // This simple replace works for the example SVG where colors are
                // written as plain names inside the style attribute.
                string updatedStyle = style.Replace("grey", "red", StringComparison.OrdinalIgnoreCase);

                // Write the modified style back to the element
                element.SetAttribute("style", updatedStyle);
            }

            // Save the modified SVG to the output file
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
