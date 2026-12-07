// Task: Load an SVG file, change the fill property of every shape via code, and save the SVG.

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
            var shapes = document.QuerySelectorAll("rect,circle,ellipse,line,polyline,polygon,path");

            foreach (Element shape in shapes)
            {
                if (shape is SVGElement svgElement)
                {
                    // Update the inline style's fill property (overrides presentation attribute)
                    svgElement.Style.SetProperty("fill", "#FF0000", string.Empty);
                }
                else
                {
                    // Fallback: set the fill attribute directly
                    shape.SetAttribute("fill", "#FF0000");
                }
            }

            document.Save(outputFile);
        }

        Console.WriteLine("Saved output.svg");
    }
}
