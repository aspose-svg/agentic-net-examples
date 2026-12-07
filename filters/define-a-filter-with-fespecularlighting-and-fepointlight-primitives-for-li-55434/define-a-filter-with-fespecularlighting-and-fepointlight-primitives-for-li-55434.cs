// Task: Define a filter with feSpecularLighting and fePointLight primitives for lighting effect; ensure a
//       complete filter in defs is referenced by a visible shape or a locally sourced image, then save the
//       SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Filters;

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
            SVGSVGElement svgRoot = document.RootElement;

            // <defs> container for definitions
            SVGDefsElement defs = (SVGDefsElement)document.CreateElementNS(SvgNamespace, "defs");
            svgRoot.AppendChild(defs);

            // <filter> element that will hold the lighting primitives
            SVGFilterElement filter = (SVGFilterElement)document.CreateElementNS(SvgNamespace, "filter");
            filter.Id = "specularLight";
            defs.AppendChild(filter);

            // <feSpecularLighting> primitive
            SVGFESpecularLightingElement specular = (SVGFESpecularLightingElement)document.CreateElementNS(SvgNamespace, "feSpecularLighting");
            specular.In1.BaseVal = "SourceAlpha";               // use the alpha channel as bump map
            specular.SetAttribute("result", "light");           // name of the output buffer
            specular.SetAttribute("specularExponent", "30");   // shininess
            specular.SetAttribute("lighting-color", "#ffffff"); // light colour
            filter.AppendChild(specular);

            // <fePointLight> child of <feSpecularLighting>
            SVGFEPointLightElement pointLight = (SVGFEPointLightElement)document.CreateElementNS(SvgNamespace, "fePointLight");
            pointLight.SetAttribute("x", "70");
            pointLight.SetAttribute("y", "70");
            pointLight.SetAttribute("z", "150");
            specular.AppendChild(pointLight);

            // A visible rectangle that uses the filter
            SVGRectElement rect = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");
            rect.X.BaseVal.Value = 40;
            rect.Y.BaseVal.Value = 40;
            rect.Width.BaseVal.Value = 150;
            rect.Height.BaseVal.Value = 150;
            rect.SetAttribute("fill", "teal");
            rect.SetAttribute("filter", "url(#specularLight)");
            svgRoot.AppendChild(rect);

            // Save the SVG document
            string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
