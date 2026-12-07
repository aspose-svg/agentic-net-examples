// Task: Load an SVG, retrieve a group's style attribute, and write it to a local text file.

using System;
using System.IO;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        const string svgFile = "input.svg";
        const string outputFile = "group-style.txt";

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(svgFile))
        {
            // Locate the <g> element with id="shapesGroup"
            SVGGElement group = document.RootElement.QuerySelector("#shapesGroup") as SVGGElement;
            if (group == null)
                throw new InvalidOperationException("Group with id 'shapesGroup' not found.");

            // Retrieve the value of its 'style' attribute (provide a fallback if not set)
            string styleValue = group.GetAttribute("style");
            if (string.IsNullOrWhiteSpace(styleValue))
                styleValue = "(no style attribute)";

            // Write the retrieved style to a local text file
            File.WriteAllText(outputFile, styleValue);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
