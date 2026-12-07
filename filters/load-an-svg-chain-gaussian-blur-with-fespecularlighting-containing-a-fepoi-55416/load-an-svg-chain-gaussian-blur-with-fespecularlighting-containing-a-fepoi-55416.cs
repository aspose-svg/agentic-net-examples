// Task: Load an SVG, chain Gaussian blur with feSpecularLighting containing a fePointLight, apply the
//       completed filter to a rectangle, and save; ensure a complete filter in defs is referenced by a
//       visible shape or a locally sourced image, then save the SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // SVG namespace URI
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Load the existing SVG file (input.svg must be present in the working directory)
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Root <svg> element
            SVGSVGElement svgElement = document.RootElement;

            // Create a <defs> element and add it to the root if not already present
            SVGDefsElement defsElement = (SVGDefsElement)document.CreateElementNS(SvgNamespace, "defs");
            svgElement.AppendChild(defsElement);

            // Create a <filter> element with an id
            SVGFilterElement filterElement = (SVGFilterElement)document.CreateElementNS(SvgNamespace, "filter");
            filterElement.Id = "light";
            defsElement.AppendChild(filterElement);

            // ---- feGaussianBlur primitive ----
            SVGFEGaussianBlurElement blurElement = (SVGFEGaussianBlurElement)document.CreateElementNS(SvgNamespace, "feGaussianBlur");
            blurElement.StdDeviationX.BaseVal = 5;
            blurElement.StdDeviationY.BaseVal = 5;
            blurElement.In1.BaseVal = "SourceAlpha";
            blurElement.Result.BaseVal = "blur";
            filterElement.AppendChild(blurElement);

            // ---- feSpecularLighting primitive ----
            SVGFESpecularLightingElement specularElement = (SVGFESpecularLightingElement)document.CreateElementNS(SvgNamespace, "feSpecularLighting");
            specularElement.In1.BaseVal = "blur";
            specularElement.SetAttribute("result", "light");
            specularElement.SetAttribute("specularExponent", "30");
            specularElement.SetAttribute("lighting-color", "#ddd");
            filterElement.AppendChild(specularElement);

            // ---- fePointLight child of feSpecularLighting ----
            SVGFEPointLightElement pointLightElement = (SVGFEPointLightElement)document.CreateElementNS(SvgNamespace, "fePointLight");
            pointLightElement.SetAttribute("x", "70");
            pointLightElement.SetAttribute("y", "70");
            pointLightElement.SetAttribute("z", "150");
            specularElement.AppendChild(pointLightElement);

            // Create a rectangle that uses the filter
            SVGRectElement rectElement = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");
            rectElement.X.BaseVal.Value = 40;
            rectElement.Y.BaseVal.Value = 40;
            rectElement.Width.BaseVal.Value = 150;
            rectElement.Height.BaseVal.Value = 150;
            rectElement.SetAttribute("fill", "Teal");
            rectElement.SetAttribute("filter", "url(#light)");
            svgElement.AppendChild(rectElement);

            // Save the modified SVG
            string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
