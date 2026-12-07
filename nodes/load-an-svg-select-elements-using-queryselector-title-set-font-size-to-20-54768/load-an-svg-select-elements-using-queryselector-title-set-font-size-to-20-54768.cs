// Task: Load an SVG, select elements using QuerySelector(".title"), set font-size to 20, and save the
//       result.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Create a simple SVG file that contains an element with class "title"
        const string sourcePath = "source.svg";
        string svgMarkup = @"<svg xmlns=""http://www.w3.org/2000/svg"" width=""200"" height=""100"">
    <text class=""title"" x=""10"" y=""20"">Sample Title</text>
    <rect width=""50"" height=""20"" x=""10"" y=""30"" fill=""blue""/>
</svg>";
        File.WriteAllText(sourcePath, svgMarkup);

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(sourcePath))
        {
            // Find the first element that matches the selector ".title"
            Element titleElement = document.QuerySelector(".title");
            if (titleElement == null)
                throw new InvalidOperationException("No element with class 'title' was found.");

            // Set its font-size to 20px
            if (titleElement is SVGElement svgElement)
            {
                svgElement.Style.FontSize = "20px";
            }
            else
            {
                throw new InvalidOperationException("Selected element does not support inline style.");
            }

            // Save the edited SVG
            const string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
