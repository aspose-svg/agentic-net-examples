// Task: Create a gradient with custom stop colors, apply it to a polygon stroke, and output the SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Create a new empty SVG document.
        using (var document = new SVGDocument())
        {
            // Root <svg> element.
            var svgRoot = document.RootElement;
            svgRoot.SetAttribute("width", "300");
            svgRoot.SetAttribute("height", "200");

            const string SvgNamespace = "http://www.w3.org/2000/svg";

            // <defs> container for reusable definitions.
            var defs = (Element)document.CreateElementNS(SvgNamespace, "defs");
            svgRoot.AppendChild(defs);

            // Create a linear gradient with three custom stops.
            var linearGrad = (SVGLinearGradientElement)document.CreateElementNS(SvgNamespace, "linearGradient");
            linearGrad.SetAttribute("id", "myGradient");
            linearGrad.SetAttribute("x1", "0%");
            linearGrad.SetAttribute("y1", "0%");
            linearGrad.SetAttribute("x2", "100%");
            linearGrad.SetAttribute("y2", "0%");
            defs.AppendChild(linearGrad);

            // Stop 1 – red at 0%
            var stop1 = (SVGStopElement)document.CreateElementNS(SvgNamespace, "stop");
            stop1.SetAttribute("offset", "0%");
            stop1.SetAttribute("stop-color", "#ff0000");
            linearGrad.AppendChild(stop1);

            // Stop 2 – green at 50%
            var stop2 = (SVGStopElement)document.CreateElementNS(SvgNamespace, "stop");
            stop2.SetAttribute("offset", "50%");
            stop2.SetAttribute("stop-color", "#00ff00");
            linearGrad.AppendChild(stop2);

            // Stop 3 – blue at 100%
            var stop3 = (SVGStopElement)document.CreateElementNS(SvgNamespace, "stop");
            stop3.SetAttribute("offset", "100%");
            stop3.SetAttribute("stop-color", "#0000ff");
            linearGrad.AppendChild(stop3);

            // Build a polygon and apply the gradient to its stroke.
            var polygonBuilder = new SVGPolygonElementBuilder();
            polygonBuilder.Attribute("points", "50,150 150,50 250,150"); // triangle shape
            polygonBuilder.Attribute("stroke", "url(#myGradient)");   // use gradient as stroke
            polygonBuilder.StrokeWidth(4);
            polygonBuilder.Attribute("fill", "none");
            var polygon = polygonBuilder.Build(document);
            svgRoot.AppendChild(polygon);

            // Save the SVG file.
            document.Save("output.svg");
            Console.WriteLine("Saved output.svg");
        }
    }
}
