// Task: Load an SVG, change stroke color of all <polyline> elements to the named color blue, then save.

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
            SVGSVGElement root = document.RootElement;

            NodeList polylineNodes = root.QuerySelectorAll("polyline");

            foreach (Node node in polylineNodes)
            {
                if (node is SVGPolylineElement polyline)
                {
                    // Set stroke via inline style to override stylesheet rules
                    polyline.Style.SetProperty("stroke", "blue", string.Empty);
                }
            }

            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
