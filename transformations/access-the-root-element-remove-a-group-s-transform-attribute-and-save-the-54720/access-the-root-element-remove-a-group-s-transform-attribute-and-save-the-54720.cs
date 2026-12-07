// Task: Access the root element, remove a group's transform attribute, and save the SVG to a file.

using System;
using System.IO;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        const string sourcePath = "source.svg";
        const string outputPath = "output.svg";

        // Create a simple SVG file with a group that has a transform attribute
        if (!File.Exists(sourcePath))
        {
            string svgContent = @"<svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'>
  <g id='shapesGroup' transform='translate(30,40)'>
    <rect x='10' y='10' width='50' height='50' fill='red' />
  </g>
</svg>";
            File.WriteAllText(sourcePath, svgContent);
        }

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(sourcePath))
        {
            // Access the root <svg> element
            SVGSVGElement root = document.RootElement;

            // Locate the group with id "shapesGroup"
            SVGGElement group = root.QuerySelector("#shapesGroup") as SVGGElement;

            // Remove its transform attribute if present
            if (group != null && group.HasAttribute("transform"))
            {
                group.RemoveAttribute("transform");
            }

            // Save the modified SVG
            document.Save(outputPath);
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
