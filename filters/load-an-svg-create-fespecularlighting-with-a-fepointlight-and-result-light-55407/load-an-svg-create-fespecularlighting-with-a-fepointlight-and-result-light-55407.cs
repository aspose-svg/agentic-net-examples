// Task: Load an SVG, create feSpecularLighting with a fePointLight and result lightOut, feed lightOut to
//       feDropShadow, apply the filter to a shape, and save; ensure a complete filter in defs is referenced
//       by a visible shape or a locally sourced image, then save the SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Filters;

class Program
{
    // SVG namespace URI used for creating elements.
    private const string SvgNamespace = "http://www.w3.org/2000/svg";

    static void Main()
    {
        // Load the existing SVG file.
        using (var document = new SVGDocument("input.svg"))
        {
            // Root <svg> element.
            var svgRoot = document.RootElement;

            // Ensure a <defs> element exists.
            var defs = (SVGDefsElement)document.CreateElementNS(SvgNamespace, "defs");
            svgRoot.AppendChild(defs);

            // Create a <filter> element and give it an id.
            var filter = (SVGFilterElement)document.CreateElementNS(SvgNamespace, "filter");
            filter.Id = "myFilter";
            defs.AppendChild(filter);

            // ---------- feSpecularLighting with fePointLight ----------
            var specular = (SVGElement)document.CreateElementNS(SvgNamespace, "feSpecularLighting");
            specular.SetAttribute("in", "SourceAlpha");
            specular.SetAttribute("result", "lightOut");
            specular.SetAttribute("specularExponent", "30");
            specular.SetAttribute("lighting-color", "#ddd");
            filter.AppendChild(specular);

            var pointLight = (SVGElement)document.CreateElementNS(SvgNamespace, "fePointLight");
            pointLight.SetAttribute("x", "70");
            pointLight.SetAttribute("y", "70");
            pointLight.SetAttribute("z", "150");
            specular.AppendChild(pointLight);

            // ---------- feDropShadow that uses the result of the lighting ----------
            var dropShadowBuilder = new SVGFEDropShadowElementBuilder();
            var dropShadow = (SVGFEDropShadowElement)dropShadowBuilder.Build(document);
            // Use the lighting result as input.
            dropShadow.In1.BaseVal = "lightOut";
            // Set offset and blur.
            dropShadow.Dx.BaseVal = 2;
            dropShadow.Dy.BaseVal = 2;
            dropShadow.SetStdDeviation(2, 2);
            // Store the shadow in a temporary buffer.
            dropShadow.Result.BaseVal = "shadow";
            filter.AppendChild(dropShadow);

            // ---------- feComposite to combine the shadow with the original graphic ----------
            var composite = (SVGElement)document.CreateElementNS(SvgNamespace, "feComposite");
            composite.SetAttribute("in", "SourceGraphic");
            composite.SetAttribute("in2", "shadow");
            composite.SetAttribute("operator", "over");
            filter.AppendChild(composite);

            // ---------- Shape that references the filter ----------
            var rect = (SVGElement)document.CreateElementNS(SvgNamespace, "rect");
            rect.SetAttribute("x", "50");
            rect.SetAttribute("y", "50");
            rect.SetAttribute("width", "200");
            rect.SetAttribute("height", "150");
            rect.SetAttribute("fill", "teal");
            rect.SetAttribute("filter", "url(#myFilter)");
            svgRoot.AppendChild(rect);

            // Save the modified SVG.
            document.Save("output.svg");
        }

        Console.WriteLine("Saved output.svg");
    }
}
