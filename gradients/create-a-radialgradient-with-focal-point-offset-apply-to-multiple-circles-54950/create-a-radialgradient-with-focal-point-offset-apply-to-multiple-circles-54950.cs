// Task: Create a radialGradient with focal point offset, apply to multiple circles, then save SVG.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        using (SVGDocument document = new SVGDocument())
        {
            SVGSVGElement svgRoot = document.RootElement;

            // Ensure a <defs> element exists
            SVGDefsElement defs = (SVGDefsElement)document.CreateElementNS(SvgNamespace, "defs");
            svgRoot.AppendChild(defs);

            // Create a radial gradient with a focal point offset
            SVGRadialGradientElement radial = (SVGRadialGradientElement)document.CreateElementNS(SvgNamespace, "radialGradient");
            radial.Id = "FocalRadial";
            radial.Cx.BaseVal.ValueAsString = "0.5";
            radial.Cy.BaseVal.ValueAsString = "0.5";
            radial.R.BaseVal.ValueAsString = "0.8";
            radial.Fx.BaseVal.ValueAsString = "25%";
            radial.Fy.BaseVal.ValueAsString = "25%";
            defs.AppendChild(radial);

            // Add gradient stops
            SVGStopElement stop1 = (SVGStopElement)document.CreateElementNS(SvgNamespace, "stop");
            stop1.SetAttribute("offset", "0%");
            stop1.SetAttribute("stop-color", "gold");
            radial.AppendChild(stop1);

            SVGStopElement stop2 = (SVGStopElement)document.CreateElementNS(SvgNamespace, "stop");
            stop2.SetAttribute("offset", "60%");
            stop2.SetAttribute("stop-color", "orange");
            radial.AppendChild(stop2);

            SVGStopElement stop3 = (SVGStopElement)document.CreateElementNS(SvgNamespace, "stop");
            stop3.SetAttribute("offset", "100%");
            stop3.SetAttribute("stop-color", "darkred");
            radial.AppendChild(stop3);

            // Helper to create a circle with given geometry and apply the gradient fill
            void AddCircle(float cx, float cy, float r)
            {
                SVGCircleElement circle = (SVGCircleElement)document.CreateElementNS(SvgNamespace, "circle");
                circle.Cx.BaseVal.Value = cx;
                circle.Cy.BaseVal.Value = cy;
                circle.R.BaseVal.Value = r;
                circle.SetAttribute("fill", "url(#FocalRadial)");
                svgRoot.AppendChild(circle);
            }

            // Add multiple circles that use the radial gradient
            AddCircle(120f, 120f, 80f);
            AddCircle(300f, 80f, 60f);
            AddCircle(200f, 200f, 100f);

            // Save the SVG file
            string outputPath = "radial-focal.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
