// Task: Load an SVG, select line elements with QuerySelectorAll, remove their stroke-dasharray attributes,
//       and save the SVG.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Collections;

class Program
{
    static void Main()
    {
        // Path for the temporary source SVG
        const string sourcePath = "source.svg";
        // Path for the edited output SVG
        const string outputPath = "output.svg";

        // Create a simple SVG with two <line> elements,
        // one of them has a stroke-dasharray attribute.
        string svgContent = @"<svg xmlns=""http://www.w3.org/2000/svg"" width=""200"" height=""100"">
  <line id=""line1"" x1=""10"" y1=""10"" x2=""190"" y2=""10"" stroke=""black"" stroke-dasharray=""5,5""/>
  <line id=""line2"" x1=""10"" y1=""30"" x2=""190"" y2=""30"" stroke=""red""/>
  <rect x=""10"" y=""50"" width=""180"" height=""40"" fill=""blue""/>
</svg>";

        // Write the source SVG to disk
        File.WriteAllText(sourcePath, svgContent);

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(sourcePath))
        {
            // Get the root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // Select all <line> elements using QuerySelectorAll
            NodeList lineNodes = svgRoot.QuerySelectorAll("line");

            // Remove the stroke-dasharray attribute from each line
            foreach (Node node in lineNodes)
            {
                if (node is SVGLineElement line)
                {
                    line.RemoveAttribute("stroke-dasharray");
                }
            }

            // Save the edited SVG
            document.Save(outputPath);
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
