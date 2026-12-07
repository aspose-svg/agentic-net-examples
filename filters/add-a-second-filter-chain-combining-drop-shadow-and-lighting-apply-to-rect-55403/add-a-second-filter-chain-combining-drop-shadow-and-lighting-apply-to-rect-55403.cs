// Task: Add a second filter chain combining drop shadow and lighting, apply to rectangle, and save SVG;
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

        // Create a new empty SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Get the root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // -----------------------------------------------------------------
            // Create <defs> and a filter that combines drop shadow and lighting
            // -----------------------------------------------------------------
            var defs = (SVGDefsElement)document.CreateElementNS(SvgNamespace, "defs");
            svgRoot.AppendChild(defs);

            var filter = (SVGFilterElement)document.CreateElementNS(SvgNamespace, "filter");
            filter.SetAttribute("id", "shadowLighting");
            filter.SetAttribute("x", "-20");
            filter.SetAttribute("y", "-20");
            filter.SetAttribute("width", "200");
            filter.SetAttribute("height", "200");
            defs.AppendChild(filter);

            // Drop shadow primitive (feDropShadow)
            var dropShadowBuilder = new SVGFEDropShadowElementBuilder()
                                        .Dx(5)
                                        .Dy(5)
                                        .StdDeviation(2);
            SVGFEDropShadowElement dropShadow = dropShadowBuilder.Build(document);
            dropShadow.SetAttribute("result", "shadow");
            filter.AppendChild(dropShadow);

            // Lighting primitive (feDiffuseLighting) reading the shadow result
            var diffuseLighting = document.CreateElementNS(SvgNamespace, "feDiffuseLighting");
            diffuseLighting.SetAttribute("in", "shadow");
            diffuseLighting.SetAttribute("surfaceScale", "1");
            diffuseLighting.SetAttribute("diffuseConstant", "1");
            diffuseLighting.SetAttribute("result", "lit");

            var distantLight = document.CreateElementNS(SvgNamespace, "feDistantLight");
            distantLight.SetAttribute("azimuth", "45");
            distantLight.SetAttribute("elevation", "55");

            diffuseLighting.AppendChild(distantLight);
            filter.AppendChild(diffuseLighting);

            // Blend the lighting result with the original graphic
            var blend = document.CreateElementNS(SvgNamespace, "feBlend");
            blend.SetAttribute("in", "SourceGraphic");
            blend.SetAttribute("in2", "lit");
            blend.SetAttribute("mode", "normal");
            filter.AppendChild(blend);

            // -------------------------------------------------
            // Create a rectangle that uses the combined filter
            // -------------------------------------------------
            var rect = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");
            rect.X.BaseVal.Value = 50;
            rect.Y.BaseVal.Value = 50;
            rect.Width.BaseVal.Value = 120;
            rect.Height.BaseVal.Value = 80;
            rect.SetAttribute("fill", "orange");
            rect.SetAttribute("filter", "url(#shadowLighting)");

            svgRoot.AppendChild(rect);

            // Save the SVG document
            const string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
