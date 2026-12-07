// Task: Inject a style element containing multiple CSS selectors, append to root, and save SVG.

// Program.cs
// Injects a <style> element with CSS rules into an existing SVG and saves the result.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Path to the source SVG file (present in the sandbox)
        string inputPath = "input.svg";
        // Path for the modified SVG output
        string outputPath = "output.svg";

        // Load the existing SVG document
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Get the root <svg> element
            SVGSVGElement root = document.RootElement;

            // Create a new <style> element in the SVG namespace
            const string SvgNamespace = "http://www.w3.org/2000/svg";
            Element styleElement = document.CreateElementNS(SvgNamespace, "style");

            // Define multiple CSS selectors and their rules
            string css = @"
                /* Global rectangle fill */
                rect { fill: #ffcc00; }

                /* Class .shape defined in the original file */
                .shape { stroke: #222222; stroke-width: 2; }

                /* Specific ID selector */
                #text1 { font-size: 24px; fill: darkblue; }
            ";

            // Insert the CSS text into the <style> element
            styleElement.InnerHTML = css.Trim();

            // Append the <style> element as the last child of the root <svg>
            root.AppendChild(styleElement);

            // Save the modified SVG document
            document.Save(outputPath);
        }

        Console.WriteLine("Saved output.svg");
    }
}
