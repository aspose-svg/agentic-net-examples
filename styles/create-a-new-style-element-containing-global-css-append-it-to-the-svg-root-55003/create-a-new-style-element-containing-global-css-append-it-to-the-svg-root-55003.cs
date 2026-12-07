// Task: Create a new Style element containing global CSS, append it to the SVG root, and save the document.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Paths for the input SVG and the output SVG.
        const string inputPath = "input.svg";
        const string outputPath = "output.svg";
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Load the existing SVG document.
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Get the root <svg> element.
            SVGSVGElement root = document.RootElement;

            // Create a new <style> element.
            Element styleElement = document.CreateElementNS(SvgNamespace, "style");

            // Define global CSS rules that actually match elements in the document.
            const string css = @"
                /* Global CSS rules */
                .shape { fill: #3A86FF; stroke: #222222; stroke-width: 2; }
                text { font-size: 24px; font-family: Arial, sans-serif; }
            ";

            // Insert the CSS text into the <style> element.
            styleElement.InnerHTML = css.Trim();

            // Append the <style> element to the root <svg>.
            root.AppendChild(styleElement);

            // Save the modified document.
            document.Save(outputPath);
        }

        Console.WriteLine("Saved " + outputPath);
    }
}
