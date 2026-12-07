// Task: Load an SVG document, select elements using the CSS selector ".highlight", set stroke-width to 2,
//       then save.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Collections;

class Program
{
    static void Main()
    {
        // Create a simple SVG markup with some elements having class "highlight"
        string svgContent = @"<svg xmlns=""http://www.w3.org/2000/svg"" width=""200"" height=""200"">
  <rect id=""r1"" class=""highlight"" x=""10"" y=""10"" width=""50"" height=""50"" fill=""red""/>
  <circle id=""c1"" cx=""100"" cy=""100"" r=""30"" fill=""blue""/>
  <ellipse id=""e1"" class=""highlight"" cx=""150"" cy=""50"" rx=""20"" ry=""10"" fill=""green""/>
</svg>";

        // Save the source SVG file
        const string sourcePath = "source.svg";
        using (SVGDocument sourceDoc = new SVGDocument(svgContent, "."))
        {
            sourceDoc.Save(sourcePath);
        }

        // Load the SVG document we just created
        using (SVGDocument document = new SVGDocument(sourcePath))
        {
            // Find all elements with class "highlight"
            NodeList highlightedNodes = document.QuerySelectorAll(".highlight");

            // Set stroke-width="2" on each matched element
            foreach (Node node in highlightedNodes)
            {
                if (node is Element element)
                {
                    element.SetAttribute("stroke-width", "2");
                }
            }

            // Save the edited SVG
            const string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
