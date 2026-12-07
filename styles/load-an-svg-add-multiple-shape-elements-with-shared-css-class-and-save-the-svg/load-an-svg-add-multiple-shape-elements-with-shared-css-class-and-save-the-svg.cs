// Task: Load an SVG, add multiple shape elements with shared CSS class, and save the SVG.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // Paths to the input SVG and the output SVG.
        const string inputPath = "input.svg";
        const string outputPath = "output.svg";

        // SVG namespace constant.
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Load the existing SVG document.
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Get the root <svg> element.
            SVGSVGElement root = document.RootElement;

            // ---------- Add a rectangle ----------
            var rect = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");
            rect.X.BaseVal.Value = 20;   // X position
            rect.Y.BaseVal.Value = 20;   // Y position
            rect.Width.BaseVal.Value = 80;
            rect.Height.BaseVal.Value = 40;
            rect.SetAttribute("class", "shape"); // Shared CSS class
            root.AppendChild(rect);

            // ---------- Add a circle ----------
            var circle = (SVGCircleElement)document.CreateElementNS(SvgNamespace, "circle");
            circle.Cx.BaseVal.Value = 150;
            circle.Cy.BaseVal.Value = 40;
            circle.R.BaseVal.Value = 30;
            circle.SetAttribute("class", "shape"); // Shared CSS class
            root.AppendChild(circle);

            // ---------- Add an ellipse ----------
            var ellipse = (SVGEllipseElement)document.CreateElementNS(SvgNamespace, "ellipse");
            ellipse.Cx.BaseVal.Value = 260;
            ellipse.Cy.BaseVal.Value = 60;
            ellipse.Rx.BaseVal.Value = 40;
            ellipse.Ry.BaseVal.Value = 20;
            ellipse.SetAttribute("class", "shape"); // Shared CSS class
            root.AppendChild(ellipse);

            // Save the modified SVG.
            document.Save(outputPath);
        }

        Console.WriteLine("Saved output.svg");
    }
}
