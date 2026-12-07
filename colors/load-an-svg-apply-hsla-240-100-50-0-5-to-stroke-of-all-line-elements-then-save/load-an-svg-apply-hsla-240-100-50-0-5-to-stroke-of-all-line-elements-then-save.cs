// Task: Load an SVG, apply HSLA 240,100%,50%,0.5 to stroke of all <line> elements, then save.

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
            // Select all <line> elements in the document
            var lineElements = document.QuerySelectorAll("line");

            // Apply the HSLA color with 50% opacity to the stroke of each line using an inline style
            foreach (Element line in lineElements)
            {
                if (line is SVGElement svgLine)
                {
                    svgLine.Style.SetProperty("stroke", "hsla(240, 100%, 50%, 0.5)", string.Empty);
                }
            }

            // Save the modified SVG to a new file
            document.Save("output.svg");
        }

        Console.WriteLine("Saved output.svg");
    }
}
