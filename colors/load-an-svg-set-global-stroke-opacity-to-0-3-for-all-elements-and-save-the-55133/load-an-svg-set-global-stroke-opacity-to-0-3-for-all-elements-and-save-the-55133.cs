// Task: Load an SVG, set global stroke-opacity to 0.3 for all elements and save the updated file.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // Load the SVG file from the current working directory
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Apply a global stroke opacity of 0.3.
            // Setting the attribute on the root <svg> element makes it inherit to all child elements.
            document.RootElement.SetAttribute("stroke-opacity", "0.3");

            // Save the modified SVG back to a new file
            document.Save("output.svg");
        }

        Console.WriteLine("Saved output.svg");
    }
}
