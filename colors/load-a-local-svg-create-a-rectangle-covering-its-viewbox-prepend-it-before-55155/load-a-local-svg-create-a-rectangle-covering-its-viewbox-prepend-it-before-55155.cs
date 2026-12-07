// Task: Load a local SVG, create a rectangle covering its viewBox, prepend it before painted content, set
//       its fill to #4682b4 using an internal CSS rule, and save the updated SVG.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // Path to the source SVG file (present in the working directory)
        string inputPath = "input.svg";
        // Path for the updated SVG file
        string outputPath = "output.svg";

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Root <svg> element
            SVGSVGElement svgElement = document.RootElement;

            // SVG namespace URI
            const string SvgNamespace = "http://www.w3.org/2000/svg";

            // ----- Determine the viewBox dimensions -----
            // Expected format: "minX minY width height"
            string viewBox = svgElement.GetAttribute("viewBox");
            float minX = 0, minY = 0, vbWidth = 0, vbHeight = 0;

            if (!string.IsNullOrWhiteSpace(viewBox))
            {
                string[] parts = viewBox.Split(new[] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length == 4 &&
                    float.TryParse(parts[0], out minX) &&
                    float.TryParse(parts[1], out minY) &&
                    float.TryParse(parts[2], out vbWidth) &&
                    float.TryParse(parts[3], out vbHeight))
                {
                    // parsed successfully
                }
                else
                {
                    throw new InvalidOperationException("Unable to parse viewBox attribute.");
                }
            }
            else
            {
                // Fallback to width/height attributes if viewBox is missing
                string widthStr = svgElement.GetAttribute("width");
                string heightStr = svgElement.GetAttribute("height");
                if (!float.TryParse(widthStr, out vbWidth) || !float.TryParse(heightStr, out vbHeight))
                    throw new InvalidOperationException("SVG does not contain viewBox or width/height attributes.");
            }

            // ----- Create a <style> element with an internal CSS rule -----
            // The rule targets a rectangle with class "bg" and sets its fill colour.
            SVGElement styleElement = (SVGElement)document.CreateElementNS(SvgNamespace, "style");
            styleElement.SetAttribute("type", "text/css");
            // The CSS text is stored as the element's inner text.
            // Aspose.SVG allows setting the text via the 'TextContent' property (inherited from Node).
            styleElement.TextContent = ".bg { fill: #4682b4; }";

            // Insert the style element as the first child of <svg>
            svgElement.InsertBefore(styleElement, svgElement.FirstChild);

            // ----- Create a rectangle that covers the entire viewBox -----
            SVGRectElement rectElement = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");
            rectElement.X.BaseVal.Value = minX;
            rectElement.Y.BaseVal.Value = minY;
            rectElement.Width.BaseVal.Value = vbWidth;
            rectElement.Height.BaseVal.Value = vbHeight;
            // Assign the CSS class defined above
            rectElement.SetAttribute("class", "bg");

            // Insert the rectangle right after the style element (still before any painted content)
            svgElement.InsertBefore(rectElement, styleElement.NextSibling);

            // ----- Save the modified SVG -----
            document.Save(outputPath);
        }

        Console.WriteLine("Saved output.svg");
    }
}
