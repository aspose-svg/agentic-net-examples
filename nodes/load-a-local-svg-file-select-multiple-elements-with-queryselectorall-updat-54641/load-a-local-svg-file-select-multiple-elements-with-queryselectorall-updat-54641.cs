// Task: Load a local SVG file, select multiple elements with QuerySelectorAll, update their opacity, and
//       save.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Collections;

class Program
{
    static void Main()
    {
        // Paths to the input SVG and the output SVG
        string inputPath = "input.svg";
        string outputPath = "output.svg";

        // Load the SVG document from the local file
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Select all elements that have the CSS class "shape"
            NodeList selectedNodes = document.QuerySelectorAll(".shape");

            // Set the opacity attribute for each selected element
            foreach (Node node in selectedNodes)
            {
                if (node is Element element)
                {
                    element.SetAttribute("opacity", "0.5");
                }
            }

            // Save the edited SVG document
            document.Save(outputPath);
        }

        Console.WriteLine("Saved output.svg");
    }
}
