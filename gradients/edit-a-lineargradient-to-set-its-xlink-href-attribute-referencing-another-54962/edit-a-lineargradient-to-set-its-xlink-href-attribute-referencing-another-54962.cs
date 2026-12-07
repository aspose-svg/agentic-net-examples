// Task: Edit a linearGradient to set its xlink:href attribute referencing another gradient, creating a
//       gradient inheritance chain, then save.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // Create a new empty SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // SVG namespace URI
            const string SvgNamespace = "http://www.w3.org/2000/svg";

            // Create <defs> container and add it to the root
            SVGDefsElement defs = (SVGDefsElement)document.CreateElementNS(SvgNamespace, "defs");
            svgRoot.AppendChild(defs);

            // ----- Base gradient (the one to be referenced) -----
            SVGLinearGradientElement baseGradient = (SVGLinearGradientElement)document.CreateElementNS(SvgNamespace, "linearGradient");
            baseGradient.Id = "baseGradient";
            baseGradient.X1.BaseVal.ValueAsString = "0%";
            baseGradient.Y1.BaseVal.ValueAsString = "0%";
            baseGradient.X2.BaseVal.ValueAsString = "100%";
            baseGradient.Y2.BaseVal.ValueAsString = "0%";

            // Add two color stops to the base gradient
            SVGStopElement stop1 = (SVGStopElement)document.CreateElementNS(SvgNamespace, "stop");
            stop1.SetAttribute("offset", "0%");
            stop1.SetAttribute("stop-color", "red");
            baseGradient.AppendChild(stop1);

            SVGStopElement stop2 = (SVGStopElement)document.CreateElementNS(SvgNamespace, "stop");
            stop2.SetAttribute("offset", "100%");
            stop2.SetAttribute("stop-color", "blue");
            baseGradient.AppendChild(stop2);

            // Append the base gradient to <defs>
            defs.AppendChild(baseGradient);

            // ----- Derived gradient (will inherit from base) -----
            SVGLinearGradientElement derivedGradient = (SVGLinearGradientElement)document.CreateElementNS(SvgNamespace, "linearGradient");
            derivedGradient.Id = "derivedGradient";

            // Set xlink:href to reference the base gradient, creating an inheritance chain
            const string XLinkNamespace = "http://www.w3.org/1999/xlink";
            derivedGradient.SetAttributeNS(XLinkNamespace, "xlink:href", "#baseGradient");

            // (Optional) Define its own geometry – not required for inheritance but kept simple
            derivedGradient.X1.BaseVal.ValueAsString = "0%";
            derivedGradient.Y1.BaseVal.ValueAsString = "0%";
            derivedGradient.X2.BaseVal.ValueAsString = "0%";
            derivedGradient.Y2.BaseVal.ValueAsString = "100%";

            // Append the derived gradient to <defs>
            defs.AppendChild(derivedGradient);

            // Create a rectangle that uses the derived gradient for its fill
            SVGRectElement rect = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");
            rect.X.BaseVal.Value = 20;
            rect.Y.BaseVal.Value = 20;
            rect.Width.BaseVal.Value = 260;
            rect.Height.BaseVal.Value = 160;
            rect.SetAttribute("fill", "url(#derivedGradient)");
            svgRoot.AppendChild(rect);

            // Save the SVG document
            const string outputFile = "output.svg";
            document.Save(outputFile);
            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
