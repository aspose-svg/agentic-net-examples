// Task: Insert a comment node into an SVG file and save the SVG with the new comment.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Paths to the input SVG and the output SVG with the added comment.
        string inputPath = "input.svg";
        string outputPath = "output.svg";

        // Load the existing SVG document.
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Create a comment node.
            // The DOM API (inherited from Document) provides CreateComment.
            Comment commentNode = document.CreateComment("Added comment using Aspose.SVG");

            // Append the comment as a child of the root <svg> element.
            SVGSVGElement root = document.RootElement;
            root.AppendChild(commentNode);

            // Save the modified SVG document.
            document.Save(outputPath);
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
