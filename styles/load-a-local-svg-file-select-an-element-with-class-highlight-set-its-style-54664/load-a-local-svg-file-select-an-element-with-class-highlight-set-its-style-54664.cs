// Task: Load a local SVG file, select an element with class "highlight", set its style to "stroke:red", and
//       save.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Create a simple SVG that contains an element with class "highlight"
        const string sourcePath = "source.svg";
        const string outputPath = "output.svg";

        string svgContent = @"<svg xmlns=""http://www.w3.org/2000/svg"" width=""200"" height=""200"">
    <rect id=""r1"" width=""100"" height=""100"" class=""highlight"" fill=""blue""/>
    <circle cx=""150"" cy=""150"" r=""30"" fill=""green""/>
</svg>";

        // Save the source SVG file
        using (SVGDocument sourceDoc = new SVGDocument(svgContent, "."))
        {
            sourceDoc.Save(sourcePath);
        }

        // Load the SVG, find the element with class "highlight", set its style, and save
        using (SVGDocument document = new SVGDocument(sourcePath))
        {
            // Select the first element that has the class "highlight"
            Element highlighted = document.QuerySelector(".highlight");
            if (highlighted == null)
            {
                Console.WriteLine("No element with class \"highlight\" was found.");
                return;
            }

            // Set the style attribute to "stroke:red"
            highlighted.SetAttribute("style", "stroke:red");

            // Save the edited SVG
            document.Save(outputPath);
        }

        Console.WriteLine("Saved output.svg");
    }
}
