// Task: Load an SVG file, change the stroke width of path elements via code, and save the resulting SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Collections;

class Program
{
    static void Main()
    {
        const string inputFile = "input.svg";
        const string outputFile = "output.svg";

        using (SVGDocument document = new SVGDocument(inputFile))
        {
            SVGSVGElement svgRoot = document.RootElement;

            NodeList pathNodes = svgRoot.QuerySelectorAll("path");

            foreach (Node node in pathNodes)
            {
                if (node is SVGPathElement pathElement)
                {
                    // Set stroke-width via inline style to override stylesheet rules
                    pathElement.Style.SetProperty("stroke-width", "5", "");
                }
            }

            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
