// Task: Add gradientTransform to linearGradient to scale it, affecting rectangle fill, then save SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Namespace used for SVG elements
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Create a new empty SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Get the root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // -------------------------------------------------
            // 1. Define a <defs> section to hold reusable objects
            // -------------------------------------------------
            Element defs = document.CreateElementNS(SvgNamespace, "defs");
            svgRoot.AppendChild(defs);

            // -------------------------------------------------
            // 2. Create a <linearGradient> with a scaling transform
            // -------------------------------------------------
            SVGLinearGradientElement linearGrad = (SVGLinearGradientElement)document.CreateElementNS(SvgNamespace, "linearGradient");
            linearGrad.SetAttribute("id", "grad1");
            linearGrad.SetAttribute("x1", "0%");
            linearGrad.SetAttribute("y1", "0%");
            linearGrad.SetAttribute("x2", "100%");
            linearGrad.SetAttribute("y2", "0%");

            // Apply a gradientTransform that scales the gradient by 0.5 (50%)
            linearGrad.SetAttribute("gradientTransform", "scale(0.5)");

            // First color stop (red at 0%)
            Element stop1 = document.CreateElementNS(SvgNamespace, "stop");
            stop1.SetAttribute("offset", "0%");
            stop1.SetAttribute("stop-color", "red");

            // Second color stop (blue at 100%)
            Element stop2 = document.CreateElementNS(SvgNamespace, "stop");
            stop2.SetAttribute("offset", "100%");
            stop2.SetAttribute("stop-color", "blue");

            // Assemble the gradient
            linearGrad.AppendChild(stop1);
            linearGrad.AppendChild(stop2);
            defs.AppendChild(linearGrad);

            // -------------------------------------------------
            // 3. Create a rectangle that uses the gradient as fill
            // -------------------------------------------------
            SVGRectElement rect = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");
            rect.SetAttribute("x", "10");
            rect.SetAttribute("y", "10");
            rect.SetAttribute("width", "200");
            rect.SetAttribute("height", "100");
            rect.SetAttribute("fill", "url(#grad1)");

            // Add the rectangle to the SVG root
            svgRoot.AppendChild(rect);

            // -------------------------------------------------
            // 4. Save the resulting SVG file
            // -------------------------------------------------
            string outputPath = "output.svg";
            document.Save(outputPath);

            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
