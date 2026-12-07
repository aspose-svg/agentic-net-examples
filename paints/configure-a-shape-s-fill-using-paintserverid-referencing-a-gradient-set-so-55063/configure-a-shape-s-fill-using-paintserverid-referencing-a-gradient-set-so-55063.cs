// Task: Configure a shape's fill using PaintServerId referencing a gradient, set solid stroke color, then
//       save SVG.

// Program.cs
using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Drawing;
using Color = System.Drawing.Color;

class Program
{
    static void Main()
    {
        // Create a new empty SVG document.
        using (SVGDocument document = new SVGDocument())
        {
            // -----------------------------------------------------------------
            // 1. Define a linear gradient in <defs> and add two stops.
            // -----------------------------------------------------------------
            // <defs>
            var defs = document.CreateElementNS("http://www.w3.org/2000/svg", "defs");
            // <linearGradient id="grad1">
            var linearGrad = document.CreateElementNS("http://www.w3.org/2000/svg", "linearGradient") as SVGLinearGradientElement;
            linearGrad.SetAttribute("id", "grad1");
            // Optional gradient vector attributes.
            linearGrad.SetAttribute("x1", "0%");
            linearGrad.SetAttribute("y1", "0%");
            linearGrad.SetAttribute("x2", "100%");
            linearGrad.SetAttribute("y2", "0%");

            // First stop: offset 0% , color red
            var stop1 = document.CreateElementNS("http://www.w3.org/2000/svg", "stop") as SVGStopElement;
            stop1.SetAttribute("offset", "0%");
            stop1.SetAttribute("stop-color", "red");
            linearGrad.AppendChild(stop1);

            // Second stop: offset 100% , color blue
            var stop2 = document.CreateElementNS("http://www.w3.org/2000/svg", "stop") as SVGStopElement;
            stop2.SetAttribute("offset", "100%");
            stop2.SetAttribute("stop-color", "blue");
            linearGrad.AppendChild(stop2);

            // Assemble <defs>
            defs.AppendChild(linearGrad);
            document.RootElement.AppendChild(defs);

            // -----------------------------------------------------------------
            // 2. Add a rectangle that uses the gradient for fill and a solid stroke.
            // -----------------------------------------------------------------
            // The builder API creates the rectangle and applies the paint settings.
            new SVGSVGElementBuilder()
                .AddRect(r => r
                    .Rect(20, 20, 200, 100)                     // x, y, width, height
                    .Fill(p => p.PaintServerId("grad1"))        // fill = url(#grad1)
                    .Stroke(Color.Green))                       // solid green stroke
                .Build(document.RootElement);

            // -----------------------------------------------------------------
            // 3. Save the SVG file.
            // -----------------------------------------------------------------
            const string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
