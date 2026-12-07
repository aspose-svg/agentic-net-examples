// Task: Create an SVG with feSpecularLighting containing a fePointLight child, apply the filter to a circle,
//       and save SVG; ensure a complete filter in defs is referenced by a visible shape or a locally sourced
//       image, then save the SVG.

// Program.cs
using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // SVG namespace URI
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Create a new empty SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Root <svg> element
            SVGSVGElement svgElement = document.RootElement;
            svgElement.SetAttribute("width", "400");
            svgElement.SetAttribute("height", "300");

            // <defs> container for definitions
            SVGDefsElement defsElement = (SVGDefsElement)document.CreateElementNS(SvgNamespace, "defs");
            svgElement.AppendChild(defsElement);

            // <filter id="light"> definition
            SVGFilterElement filterElement = (SVGFilterElement)document.CreateElementNS(SvgNamespace, "filter");
            filterElement.Id = "light";
            defsElement.AppendChild(filterElement);

            // <feSpecularLighting> primitive
            Element specularLighting = document.CreateElementNS(SvgNamespace, "feSpecularLighting");
            specularLighting.SetAttribute("in", "SourceAlpha");
            specularLighting.SetAttribute("result", "light");
            specularLighting.SetAttribute("specularExponent", "30");
            specularLighting.SetAttribute("lighting-color", "#ddd");
            filterElement.AppendChild(specularLighting);

            // <fePointLight> child of <feSpecularLighting>
            Element pointLight = document.CreateElementNS(SvgNamespace, "fePointLight");
            pointLight.SetAttribute("x", "70");
            pointLight.SetAttribute("y", "70");
            pointLight.SetAttribute("z", "150");
            specularLighting.AppendChild(pointLight);

            // <feComposite> to combine the lighting with the original graphic
            Element composite = document.CreateElementNS(SvgNamespace, "feComposite");
            composite.SetAttribute("in", "SourceGraphic");
            composite.SetAttribute("in2", "light");
            composite.SetAttribute("operator", "arithmetic");
            composite.SetAttribute("k1", "0");
            composite.SetAttribute("k2", "1");
            composite.SetAttribute("k3", "1");
            composite.SetAttribute("k4", "0");
            filterElement.AppendChild(composite);

            // Create a visible circle that uses the filter
            SVGCircleElement circle = (SVGCircleElement)document.CreateElementNS(SvgNamespace, "circle");
            circle.Cx.BaseVal.Value = 200;
            circle.Cy.BaseVal.Value = 150;
            circle.R.BaseVal.Value = 80;
            circle.SetAttribute("fill", "teal");
            circle.SetAttribute("filter", "url(#light)");
            svgElement.AppendChild(circle);

            // Save the SVG file
            string outputPath = "output.svg";
            document.Save(outputPath);

            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
