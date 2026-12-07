// Task: Create multiple <circle> elements, assign each a distinct scale(sx,sy) value, and save the combined
//       SVG.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Create a new SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Root <svg> element
            SVGSVGElement svg = document.RootElement;

            // Define circles with distinct scale factors
            var circles = new[]
            {
                new { Cx = 60.0, Cy = 60.0, R = 30.0, Fill = "red",   ScaleX = 1.0, ScaleY = 1.0 },
                new { Cx = 180.0, Cy = 60.0, R = 30.0, Fill = "green", ScaleX = 1.5, ScaleY = 0.8 },
                new { Cx = 300.0, Cy = 60.0, R = 30.0, Fill = "blue",  ScaleX = 0.5, ScaleY = 2.0 }
            };

            // Add each circle to the document with its own scale transform
            foreach (var c in circles)
            {
                SVGCircleElement circle = (SVGCircleElement)document.CreateElementNS(SvgNamespace, "circle");
                circle.Cx.BaseVal.Value = (float)c.Cx;
                circle.Cy.BaseVal.Value = (float)c.Cy;
                circle.R.BaseVal.Value = (float)c.R;
                circle.SetAttribute("fill", c.Fill);
                circle.SetAttribute("transform", $"scale({c.ScaleX},{c.ScaleY})");
                svg.AppendChild(circle);
            }

            // Save the combined SVG
            string outputFile = "scaled-circles.svg";
            document.Save(outputFile);
            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
