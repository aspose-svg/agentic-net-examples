// Task: Load a local SVG, create a rectangle covering its viewBox, prepend it before painted content, set
//       its fill to #00ffff using an inline style, and save the updated SVG.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // Load the existing SVG file (input.svg) from the working directory
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Get the root <svg> element
            SVGSVGElement svgElement = document.RootElement;

            // Retrieve the viewBox attribute (e.g., "0 0 400 300")
            string viewBox = svgElement.GetAttribute("viewBox");
            if (string.IsNullOrWhiteSpace(viewBox))
                throw new InvalidOperationException("The SVG does not contain a viewBox attribute.");

            // Parse viewBox values: minX, minY, width, height
            string[] parts = viewBox.Split(new[] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length != 4)
                throw new InvalidOperationException("Invalid viewBox format.");

            float minX = float.Parse(parts[0]);
            float minY = float.Parse(parts[1]);
            float vbWidth = float.Parse(parts[2]);
            float vbHeight = float.Parse(parts[3]);

            // Create a <rect> element that covers the entire viewBox
            const string SvgNamespace = "http://www.w3.org/2000/svg";
            SVGRectElement rectElement = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");
            rectElement.X.BaseVal.Value = minX;
            rectElement.Y.BaseVal.Value = minY;
            rectElement.Width.BaseVal.Value = vbWidth;
            rectElement.Height.BaseVal.Value = vbHeight;

            // Set fill colour using an inline style
            rectElement.Style.SetProperty("fill", "#00ffff");

            // Insert the rectangle as the first child (behind all painted content)
            svgElement.InsertBefore(rectElement, svgElement.FirstChild);

            // Save the modified SVG
            string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
