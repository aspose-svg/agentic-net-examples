// Task: Combine feDropShadow and feSpecularLighting primitives in a single filter for combined effect;
//       ensure a complete filter in defs is referenced by a visible shape or a locally sourced image, then
//       save the SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        using (var document = new SVGDocument())
        {
            // Root <svg> element
            var svgRoot = document.RootElement;

            // -------------------------------------------------
            // 1. Create <defs> and <filter> elements
            // -------------------------------------------------
            var defs = (SVGDefsElement)document.CreateElementNS(SvgNamespace, "defs");
            svgRoot.AppendChild(defs);

            var filter = (SVGFilterElement)document.CreateElementNS(SvgNamespace, "filter");
            filter.Id = "combined";
            defs.AppendChild(filter);

            // -------------------------------------------------
            // 2. Add <feDropShadow> primitive using the builder
            // -------------------------------------------------
            var dropShadowBuilder = new SVGFEDropShadowElementBuilder()
                                        .Dx(5)
                                        .Dy(5)
                                        .StdDeviation(3, null);
            var dropShadow = (SVGFEDropShadowElement)dropShadowBuilder.Build(document);
            dropShadow.Result.BaseVal = "shadow"; // give a result name
            filter.AppendChild(dropShadow);

            // -------------------------------------------------
            // 3. Add <feSpecularLighting> primitive (using generic element)
            // -------------------------------------------------
            var specular = (SVGElement)document.CreateElementNS(SvgNamespace, "feSpecularLighting");
            specular.SetAttribute("in", "shadow");          // use the drop shadow result
            specular.SetAttribute("result", "light");      // name for later use
            specular.SetAttribute("specularExponent", "30");
            specular.SetAttribute("lighting-color", "#ddd");

            // <fePointLight> child of <feSpecularLighting>
            var pointLight = document.CreateElementNS(SvgNamespace, "fePointLight");
            pointLight.SetAttribute("x", "70");
            pointLight.SetAttribute("y", "70");
            pointLight.SetAttribute("z", "150");
            specular.AppendChild(pointLight);

            filter.AppendChild(specular);

            // -------------------------------------------------
            // 4. Composite the lighting result with the original graphic
            // -------------------------------------------------
            var composite = (SVGElement)document.CreateElementNS(SvgNamespace, "feComposite");
            composite.SetAttribute("in", "SourceGraphic");
            composite.SetAttribute("in2", "light"); // use the specular result
            composite.SetAttribute("operator", "arithmetic");
            composite.SetAttribute("k1", "0");
            composite.SetAttribute("k2", "1");
            composite.SetAttribute("k3", "1");
            composite.SetAttribute("k4", "0");
            filter.AppendChild(composite);

            // -------------------------------------------------
            // 5. Create a visible shape that references the filter
            // -------------------------------------------------
            var rect = (SVGElement)document.CreateElementNS(SvgNamespace, "rect");
            rect.SetAttribute("x", "20");
            rect.SetAttribute("y", "20");
            rect.SetAttribute("width", "200");
            rect.SetAttribute("height", "100");
            rect.SetAttribute("fill", "teal");
            rect.SetAttribute("filter", "url(#combined)");
            svgRoot.AppendChild(rect);

            // -------------------------------------------------
            // 6. Save the SVG document
            // -------------------------------------------------
            const string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
