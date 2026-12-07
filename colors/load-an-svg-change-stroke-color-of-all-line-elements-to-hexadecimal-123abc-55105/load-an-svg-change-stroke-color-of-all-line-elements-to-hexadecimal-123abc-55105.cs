// Task: Load an SVG, change stroke color of all <line> elements to hexadecimal #123ABC, and save the edited
//       SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load the SVG file from the working directory
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Get the root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // Select all <line> elements in the document
            var lineElements = svgRoot.QuerySelectorAll("line");

            // Update the stroke color via inline style so it overrides any stylesheet rules
            foreach (Element element in lineElements)
            {
                if (element is SVGLineElement line)
                {
                    line.Style.SetProperty("stroke", "#123ABC", string.Empty);
                }
            }

            // Save the modified SVG back to the working directory
            string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
