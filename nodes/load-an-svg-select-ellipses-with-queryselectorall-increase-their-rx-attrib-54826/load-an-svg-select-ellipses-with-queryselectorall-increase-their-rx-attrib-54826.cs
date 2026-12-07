// Task: Load an SVG, select ellipses with QuerySelectorAll, increase their rx attributes by 10%, and save.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Collections;

class Program
{
    static void Main()
    {
        // Load the SVG file from the working directory
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Select all <ellipse> elements using a CSS selector
            NodeList ellipses = document.QuerySelectorAll("ellipse");

            // Increase the rx attribute of each ellipse by 10%
            foreach (Node node in ellipses)
            {
                if (node is SVGEllipseElement ellipse)
                {
                    ellipse.Rx.BaseVal.Value *= 1.1F;
                }
            }

            // Save the modified SVG
            document.Save("output.svg");
        }

        Console.WriteLine("Saved output.svg");
    }
}
