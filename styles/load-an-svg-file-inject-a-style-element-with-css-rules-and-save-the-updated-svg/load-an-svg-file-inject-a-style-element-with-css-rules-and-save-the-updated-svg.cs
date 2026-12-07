// Task: Load an SVG file, inject a <style> element with CSS rules, and save the updated SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        const string inputFile = "input.svg";
        const string outputFile = "output.svg";

        // Load the existing SVG document
        using (SVGDocument document = new SVGDocument(inputFile))
        {
            // Get the root <svg> element
            SVGSVGElement root = document.RootElement;

            // Create a <style> element in the SVG namespace
            const string svgNamespace = "http://www.w3.org/2000/svg";
            Element styleElement = (Element)document.CreateElementNS(svgNamespace, "style");

            // Define the CSS rules to inject (target an existing element)
            const string cssRules = "#text1{fill:red;stroke:blue;stroke-width:2}";
            styleElement.InnerHTML = cssRules;

            // Append the <style> element to the root <svg>
            root.AppendChild(styleElement);

            // Save the modified SVG
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
