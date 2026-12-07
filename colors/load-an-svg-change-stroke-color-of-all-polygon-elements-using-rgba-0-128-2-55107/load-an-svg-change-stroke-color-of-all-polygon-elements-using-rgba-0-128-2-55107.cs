// Task: Load an SVG, change stroke color of all <polygon> elements using RGBA 0,128,255,0.5, and save.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        const string inputFile = "input.svg";
        const string outputFile = "output.svg";

        using (SVGDocument document = new SVGDocument(inputFile))
        {
            // Update the stroke of every <polygon> element using an inline style
            foreach (Element element in document.RootElement.QuerySelectorAll("polygon"))
            {
                if (element is SVGElement svgElement)
                {
                    // Set the stroke color with RGBA (includes alpha)
                    svgElement.Style.SetProperty("stroke", "rgba(0,128,255,0.5)", string.Empty);
                }
            }

            // Save the modified SVG
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
