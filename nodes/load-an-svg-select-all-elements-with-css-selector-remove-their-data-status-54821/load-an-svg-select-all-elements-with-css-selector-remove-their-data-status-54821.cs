// Task: Load an SVG, select all elements with CSS selector *, remove their data-status attribute, and save.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Collections;

class Program
{
    static void Main()
    {
        // Create a small SVG file with some elements having a data-status attribute.
        const string sourcePath = "source.svg";
        string svgContent = @"<svg xmlns=""http://www.w3.org/2000/svg"" width=""200"" height=""200"">
  <rect id=""r1"" data-status=""old"" width=""50"" height=""50"" fill=""red"" />
  <circle id=""c1"" cx=""100"" cy=""100"" r=""30"" fill=""blue"" />
  <g id=""g1"" data-status=""group"">
    <path d=""M10 10 H 90 V 90 H 10 Z"" data-status=""path"" />
  </g>
</svg>";
        File.WriteAllText(sourcePath, svgContent);

        // Load the SVG document.
        using (SVGDocument document = new SVGDocument(sourcePath))
        {
            // Select every element in the document.
            NodeList allElements = document.QuerySelectorAll("*");

            // Remove the data-status attribute from each element that has it.
            foreach (Node node in allElements)
            {
                if (node is Element element && element.HasAttribute("data-status"))
                {
                    element.RemoveAttribute("data-status");
                }
            }

            // Save the edited SVG.
            const string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
