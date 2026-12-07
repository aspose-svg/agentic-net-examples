// Task: Load an SVG, select elements with class old-style, remove their style attribute, and save.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Collections;

class Program
{
    static void Main()
    {
        // Create a small SVG that contains elements with class "old-style"
        const string sourcePath = "source.svg";
        string svgContent = @"<svg xmlns=""http://www.w3.org/2000/svg"" width=""200"" height=""200"">
  <rect id=""r1"" class=""old-style"" x=""10"" y=""10"" width=""50"" height=""50"" style=""fill:red;stroke:black;""/>
  <circle id=""c1"" class=""old-style"" cx=""100"" cy=""100"" r=""30"" style=""fill:blue;""/>
  <ellipse id=""e1"" cx=""150"" cy=""50"" rx=""20"" ry=""10""/>
</svg>";
        File.WriteAllText(sourcePath, svgContent);

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(sourcePath))
        {
            // Select all elements that have the class "old-style"
            NodeList nodes = document.QuerySelectorAll(".old-style");

            // Remove the inline style attribute from each selected element
            foreach (Node node in nodes)
            {
                if (node is Element element)
                {
                    element.RemoveAttribute("style");
                }
            }

            // Save the modified SVG
            const string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
