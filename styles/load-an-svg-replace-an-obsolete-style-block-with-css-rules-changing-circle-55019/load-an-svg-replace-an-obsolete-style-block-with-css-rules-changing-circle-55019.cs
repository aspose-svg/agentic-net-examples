// Task: Load an SVG, replace an obsolete style block with CSS rules changing circle fill to blue, and save
//       SVG.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // Path to the source SVG file (present in the working directory)
        const string inputPath = "input.svg";
        const string outputPath = "output.svg";

        // SVG namespace URI used when creating new elements
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Locate the existing <style> element (if any) and remove it
            SVGStyleElement oldStyle = document.QuerySelector("style") as SVGStyleElement;
            oldStyle?.Remove();

            // Create a new <style> element
            SVGStyleElement newStyle = (SVGStyleElement)document.CreateElementNS(SvgNamespace, "style");
            // Optional: specify the MIME type for the style block
            newStyle.SetAttribute("type", "text/css");

            // CSS rule that sets all <circle> fills to blue
            const string cssRule = "circle { fill: blue; }";

            // Add the CSS text as a child text node of the <style> element
            // (CreateTextNode is part of the DOM API)
            var textNode = document.CreateTextNode(cssRule);
            newStyle.AppendChild(textNode);

            // Append the new <style> element to the root <svg> element
            document.RootElement.AppendChild(newStyle);

            // Save the modified SVG
            document.Save(outputPath);
        }

        Console.WriteLine("Saved " + outputPath);
    }
}
