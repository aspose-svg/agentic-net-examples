// Task: Load an SVG, replace its style element with new CSS that changes stroke width, and save.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    // SVG namespace URI used when creating new elements
    private const string SvgNamespace = "http://www.w3.org/2000/svg";

    static void Main()
    {
        // Input and output file names (relative to the working directory)
        const string inputPath = "input.svg";
        const string outputPath = "output.svg";

        // Load the existing SVG document
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Locate the existing <style> element (if any) and remove it
            Element oldStyle = document.QuerySelector("style");
            oldStyle?.Remove();

            // Create a new <style> element in the SVG namespace
            Element newStyle = (Element)document.CreateElementNS(SvgNamespace, "style");

            // Define the new CSS that changes the stroke width
            // (example: set stroke-width to 5 for elements with class "shape")
            newStyle.InnerHTML = ".shape { stroke-width: 5; }";

            // Append the new <style> element as the last child of the root <svg> element
            document.RootElement.AppendChild(newStyle);

            // Save the modified SVG document
            document.Save(outputPath);
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
