// Task: Load an SVG, resolve a fill conflict by removing the selected element's inline fill declaration and
//       applying a centralized CSS rule, then save SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // Paths (working directory contains the files)
        string inputPath = "input.svg";
        string outputPath = "output.svg";

        // Load the existing SVG document
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Select the element with an inline fill that we want to replace
            Element target = document.QuerySelector("#swatchStyled");
            if (target == null)
                throw new InvalidOperationException("Target element '#swatchStyled' not found.");

            // Remove only the 'fill' declaration from its inline style, keep other declarations
            if (target is SVGElement svgElement)
            {
                ICSSStyleDeclaration inlineStyle = svgElement.Style;
                inlineStyle.RemoveProperty("fill");
            }

            // Create a <style> element that defines a centralized CSS rule for the target
            const string SvgNamespace = "http://www.w3.org/2000/svg";
            Element styleElement = document.CreateElementNS(SvgNamespace, "style");
            styleElement.TextContent = "#swatchStyled { fill: grey; }";

            // Append the <style> element to the root <svg>
            document.RootElement.AppendChild(styleElement);

            // Save the modified SVG
            document.Save(outputPath);
        }

        Console.WriteLine("Saved output.svg");
    }
}
