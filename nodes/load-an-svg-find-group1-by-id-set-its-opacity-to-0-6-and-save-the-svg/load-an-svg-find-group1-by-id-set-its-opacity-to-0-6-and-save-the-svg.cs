// Task: Load an SVG, find group1 by ID, set its opacity to 0.6, and save the SVG.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Create a simple SVG containing a group with id="group1" and a visible rectangle.
        const string sourceFile = "source.svg";
        const string outputFile = "output.svg";

        string svgContent = @"<svg xmlns=""http://www.w3.org/2000/svg"" width=""200"" height=""200"">" +
                            @"<g id=""group1"">" +
                            @"<rect x=""20"" y=""20"" width=""100"" height=""100"" fill=""red""/>" +
                            @"</g>" +
                            @"</svg>";

        File.WriteAllText(sourceFile, svgContent);

        // Load the SVG, find the group, set its opacity, and save the result.
        using (SVGDocument document = new SVGDocument(sourceFile))
        {
            // Select the group by its ID.
            Element group = document.QuerySelector("#group1");
            if (group == null)
            {
                Console.WriteLine("Group with id 'group1' not found.");
                return;
            }

            // Apply the required opacity.
            group.SetAttribute("opacity", "0.6");

            // Save the modified SVG.
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
