// Task: Set feSpecularLighting specularExponent and lighting-color attributes, and configure fePointLight x,
//       y, z coordinates; ensure a complete filter in defs is referenced by a visible shape or a locally
//       sourced image, then save the SVG.

// Program.cs
using System;
using Aspose.Svg;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // SVG namespace URI
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Create a new SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // <defs> container for definitions
            SVGDefsElement defs = (SVGDefsElement)document.CreateElementNS(SvgNamespace, "defs");
            svgRoot.AppendChild(defs);

            // <filter> element that will hold the lighting effect
            SVGFilterElement filter = (SVGFilterElement)document.CreateElementNS(SvgNamespace, "filter");
            filter.Id = "light";
            defs.AppendChild(filter);

            // <feGaussianBlur> – blur the source alpha (required for lighting)
            SVGFEGaussianBlurElement blur = (SVGFEGaussianBlurElement)document.CreateElementNS(SvgNamespace, "feGaussianBlur");
            blur.StdDeviationX.BaseVal = 5;
            blur.StdDeviationY.BaseVal = 5;
            blur.SetAttribute("in", "SourceAlpha"); // corrected attribute name
            blur.SetAttribute("result", "blur");
            filter.AppendChild(blur);

            // <feSpecularLighting> – specular lighting primitive
            SVGFESpecularLightingElement specular = (SVGFESpecularLightingElement)document.CreateElementNS(SvgNamespace, "feSpecularLighting");
            specular.In1.BaseVal = "blur";
            specular.SetAttribute("result", "light");
            specular.SetAttribute("specularExponent", "30");
            specular.SetAttribute("lighting-color", "#ddd");
            filter.AppendChild(specular);

            // <fePointLight> – point light source for the specular lighting
            SVGFEPointLightElement pointLight = (SVGFEPointLightElement)document.CreateElementNS(SvgNamespace, "fePointLight");
            pointLight.SetAttribute("x", "70");
            pointLight.SetAttribute("y", "70");
            pointLight.SetAttribute("z", "150");
            specular.AppendChild(pointLight);

            // <feComposite> – combine the lighting result with the original graphic
            SVGFECompositeElement composite = (SVGFECompositeElement)document.CreateElementNS(SvgNamespace, "feComposite");
            composite.In1.BaseVal = "SourceGraphic";
            composite.In2.BaseVal = "light";
            composite.SetAttribute("operator", "arithmetic");
            composite.SetAttribute("k1", "0");
            composite.SetAttribute("k2", "1");
            composite.SetAttribute("k3", "1");
            composite.SetAttribute("k4", "0");
            filter.AppendChild(composite);

            // Visible shape that uses the filter – a simple rectangle
            SVGRectElement rect = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");
            rect.X.BaseVal.Value = 40;
            rect.Y.BaseVal.Value = 40;
            rect.Width.BaseVal.Value = 150;
            rect.Height.BaseVal.Value = 150;
            rect.SetAttribute("fill", "Teal");
            rect.SetAttribute("filter", "url(#light)");
            // Insert the rectangle as the first child of <svg>
            svgRoot.InsertBefore(rect, svgRoot.FirstChild);

            // Save the SVG file
            document.Save("output.svg");
        }

        Console.WriteLine("Saved output.svg");
    }
}
