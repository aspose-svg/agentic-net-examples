// Task: Load a local SVG file, add a new <g> group element and move existing shapes into it, and save.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Collections;

class Program
{
    static void Main()
    {
        const string SvgNamespace = "http://www.w3.org/2000/svg";
        const string inputFile = "input.svg";
        const string outputFile = "output.svg";

        // Load the existing SVG document.
        using (SVGDocument document = new SVGDocument(inputFile))
        {
            // Get the root <svg> element.
            SVGSVGElement root = document.RootElement;

            // Create a new <g> element and give it an id.
            SVGGElement group = (SVGGElement)document.CreateElementNS(SvgNamespace, "g");
            group.Id = "newGroup";

            // Append the new group to the root element.
            root.AppendChild(group);

            // Select all shape elements that should be moved into the new group.
            NodeList shapeNodes = root.QuerySelectorAll("rect, circle, ellipse, line, polyline, polygon, path");

            // Move each selected shape into the new group.
            foreach (Node node in shapeNodes)
            {
                // The node is an Element; AppendChild will automatically remove it from its current parent.
                group.AppendChild((Element)node);
            }

            // Save the modified SVG document.
            document.Save(outputFile);
        }

        Console.WriteLine("Saved output.svg");
    }
}
