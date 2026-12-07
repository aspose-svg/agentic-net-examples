// Task: Change the stroke attribute of elements in an SVG to a new value and save the document.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Path to the input SVG file (present in the working directory)
        string inputPath = "input.svg";

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Get the root <svg> element
            SVGSVGElement root = document.RootElement;

            // Select all graphic shape elements that may have a stroke
            // (rect, circle, ellipse, line, polyline, polygon, path)
            var shapes = root.QuerySelectorAll("rect,circle,ellipse,line,polyline,polygon,path");

            // Change the stroke attribute of each selected element
            foreach (Element element in shapes)
            {
                element.SetAttribute("stroke", "blue");
            }

            // Save the modified SVG to a new file
            string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine("Saved output.svg");
        }
    }
}
