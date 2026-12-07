// Task: Load an SVG, add a <style> block defining a text stroke, set SVGSaveOptions.VectorizeText to true
//       for SVGDocument.Save, and save the stroked SVG.

using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Drawing;
using Color = Aspose.Svg.Drawing.Color;

class Program
{
    static void Main()
    {
        // Load the source SVG file (input.svg is present in the working directory)
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Create a <style> element that defines a stroke for all <text> elements
            var styleElement = (SVGElement)document.CreateElementNS("http://www.w3.org/2000/svg", "style");
            styleElement.TextContent = "text { stroke: red; stroke-width: 2; fill: navy; }";
            document.RootElement.AppendChild(styleElement);

            // Configure save options to vectorize text elements into paths
            SVGSaveOptions saveOptions = new SVGSaveOptions
            {
                VectorizeText = true
            };

            // Save the modified SVG with the specified options
            document.Save("output.svg", saveOptions);
        }
    }
}
