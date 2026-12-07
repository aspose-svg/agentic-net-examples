// Task: Load an SVG, feed a shadow result to feSpecularLighting containing a fePointLight, apply the
//       completed filter to a shape, and save; ensure a complete filter in defs is referenced by a visible
//       shape or a locally sourced image, then save the SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Load the existing SVG file
        using (var document = new SVGDocument("input.svg"))
        {
            var svgRoot = document.RootElement;

            // Create <defs> element if it does not exist
            var defs = document.CreateElementNS(SvgNamespace, "defs");
            svgRoot.AppendChild(defs);

            // Create the filter element
            var filter = document.CreateElementNS(SvgNamespace, "filter");
            filter.SetAttribute("id", "lightFilter");
            defs.AppendChild(filter);

            // feGaussianBlur – blur the source alpha (shadow source)
            var blur = (SVGFEGaussianBlurElement)document.CreateElementNS(SvgNamespace, "feGaussianBlur");
            blur.In1.BaseVal = "SourceAlpha";
            blur.SetStdDeviation(5, 5);
            blur.Result.BaseVal = "blur";
            filter.AppendChild(blur);

            // feSpecularLighting – use the blurred result as bump map
            var specular = document.CreateElementNS(SvgNamespace, "feSpecularLighting");
            specular.SetAttribute("in", "blur");
            specular.SetAttribute("result", "light");
            specular.SetAttribute("specularExponent", "30");
            specular.SetAttribute("lighting-color", "#ddd");
            filter.AppendChild(specular);

            // fePointLight – point light source for the specular lighting
            var pointLight = document.CreateElementNS(SvgNamespace, "fePointLight");
            pointLight.SetAttribute("x", "70");
            pointLight.SetAttribute("y", "70");
            pointLight.SetAttribute("z", "150");
            specular.AppendChild(pointLight);

            // feComposite – combine the lighting effect with the original graphic
            var composite = document.CreateElementNS(SvgNamespace, "feComposite");
            composite.SetAttribute("in", "SourceGraphic");
            composite.SetAttribute("in2", "light");
            composite.SetAttribute("operator", "arithmetic");
            composite.SetAttribute("k1", "0");
            composite.SetAttribute("k2", "1");
            composite.SetAttribute("k3", "1");
            composite.SetAttribute("k4", "0");
            filter.AppendChild(composite);

            // Create a visible rectangle and apply the filter
            var rect = document.CreateElementNS(SvgNamespace, "rect");
            rect.SetAttribute("x", "40");
            rect.SetAttribute("y", "40");
            rect.SetAttribute("width", "150");
            rect.SetAttribute("height", "150");
            rect.SetAttribute("fill", "Teal");
            rect.SetAttribute("filter", "url(#lightFilter)");
            svgRoot.AppendChild(rect);

            // Save the modified SVG
            const string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
