// Task: Load an SVG, create a styled text element with underline decoration, set
//       SVGSaveOptions.VectorizeText to true for SVGDocument.Save, and save the SVG.

// Program.cs
using Aspose.Svg;
using Aspose.Svg.Saving;

class Program
{
    static void Main()
    {
        // Load the existing SVG file
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Create a new text element with content
            const string svgNs = "http://www.w3.org/2000/svg";
            var textElement = (SVGTextElement)document.CreateElementNS(svgNs, "text");
            textElement.SetAttribute("x", "50");
            textElement.SetAttribute("y", "50");
            textElement.SetAttribute("font-family", "Arial");
            textElement.SetAttribute("font-size", "24");
            textElement.SetAttribute("fill", "black");
            textElement.TextContent = "Underlined Sample";

            // Append the text element to the root
            document.RootElement.AppendChild(textElement);

            // Draw an underline as a line element (2–3 px below the baseline)
            var underline = (SVGElement)document.CreateElementNS(svgNs, "line");
            underline.SetAttribute("x1", "50");
            underline.SetAttribute("y1", "55"); // baseline + 5 px
            underline.SetAttribute("x2", "250"); // approximate text width
            underline.SetAttribute("y2", "55");
            underline.SetAttribute("stroke", "black");
            underline.SetAttribute("stroke-width", "2");

            // Append the underline to the root
            document.RootElement.AppendChild(underline);

            // Configure save options to vectorize text
            var saveOptions = new SVGSaveOptions
            {
                VectorizeText = true
            };

            // Save the modified SVG with vectorized text
            string outputPath = "output.svg";
            document.Save(outputPath, saveOptions);
        }
    }
}
