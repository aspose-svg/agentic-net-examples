// Task: Load an SVG, select elements with class transparent, set fill-opacity to 0.4, and save the SVG.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // -----------------------------------------------------------------
        // 1. Create a small SVG file that contains elements with class "transparent"
        // -----------------------------------------------------------------
        const string sourceFile = "source.svg";
        string svgContent = @"<svg xmlns=""http://www.w3.org/2000/svg"" width=""200"" height=""200"">
  <rect x=""10"" y=""10"" width=""50"" height=""50"" class=""transparent"" fill=""red"" />
  <circle cx=""100"" cy=""100"" r=""30"" fill=""blue"" />
  <ellipse cx=""150"" cy=""50"" rx=""20"" ry=""10"" class=""transparent"" fill=""green"" />
</svg>";

        // Write the SVG markup to a file (overwrites if it already exists)
        File.WriteAllText(sourceFile, svgContent);

        // -----------------------------------------------------------------
        // 2. Load the SVG, find all elements with class "transparent"
        // -----------------------------------------------------------------
        using (SVGDocument document = new SVGDocument(sourceFile))
        {
            // QuerySelectorAll returns a collection of matching elements.
            // The CSS selector ".transparent" selects every element whose class attribute contains "transparent".
            var transparentElements = document.QuerySelectorAll(".transparent");

            // Apply fill-opacity = 0.4 to each matched element
            foreach (Element element in transparentElements)
            {
                element.SetAttribute("fill-opacity", "0.4");
            }

            // -----------------------------------------------------------------
            // 3. Save the modified SVG
            // -----------------------------------------------------------------
            const string outputFile = "output.svg";
            document.Save(outputFile);
            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
