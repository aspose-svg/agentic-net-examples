// Task: Load an SVG, select gradient stop children inside defs, update their stop-color attributes, and
//       save.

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
            // Select all <stop> elements that are descendants of <defs>
            foreach (Element stop in document.QuerySelectorAll("defs stop"))
            {
                // Update the stop-color attribute to a new value
                stop.SetAttribute("stop-color", "#FF0000");
            }

            // Save the modified SVG to a new file
            document.Save("output.svg");
        }

        Console.WriteLine("Saved output.svg");
    }
}
