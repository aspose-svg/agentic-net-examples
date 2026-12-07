// Task: Load an SVG, create a <feColorMatrix type="saturate"> with partial desaturation, apply to text, and
//       save; use feColorMatrix type saturate and values 0.5; ensure a complete filter in defs is referenced
//       by a visible shape or a locally sourced image, then save the SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Filters;
using Aspose.Svg.DataTypes;

class Program
{
    static void Main()
    {
        // SVG namespace URI
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Load the existing SVG file (input.svg) from the working directory
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // ------------------------------------------------------------
            // 1. Create <defs> and the filter with a partial desaturation
            // ------------------------------------------------------------
            SVGDefsElement defs = (SVGDefsElement)document.CreateElementNS(SvgNamespace, "defs");
            svgRoot.AppendChild(defs);

            // <filter id="partial-desaturate">
            SVGFilterElement filter = (SVGFilterElement)document.CreateElementNS(SvgNamespace, "filter");
            filter.Id = "partial-desaturate";
            defs.AppendChild(filter);

            // <feColorMatrix type="saturate" values="0.5" in="SourceGraphic"/>
            SVGFEColorMatrixElement feColorMatrix = (SVGFEColorMatrixElement)document.CreateElementNS(SvgNamespace, "feColorMatrix");
            feColorMatrix.In1.BaseVal = "SourceGraphic";
            feColorMatrix.SetAttribute("type", "saturate");
            feColorMatrix.SetAttribute("values", "0.5");
            filter.AppendChild(feColorMatrix);

            // ------------------------------------------------------------
            // 2. Add a text element that uses the filter
            // ------------------------------------------------------------
            SVGTextElement text = (SVGTextElement)document.CreateElementNS(SvgNamespace, "text");
            text.SetAttribute("x", "20px");
            text.SetAttribute("y", "80px");
            text.SetAttribute("fill", "black");
            text.Style.FontSize = "2em";
            text.TextContent = "Partially Desaturated Text";
            text.SetAttribute("filter", "url(#partial-desaturate)");
            svgRoot.AppendChild(text);

            // ------------------------------------------------------------
            // 3. Add a local image that also references the same filter
            // ------------------------------------------------------------
            SVGImageElement image = (SVGImageElement)document.CreateElementNS(SvgNamespace, "image");
            image.Href.BaseVal = "image.png"; // local raster image
            // Set size (e.g., 96x64)
            image.Width.BaseVal.ConvertToSpecifiedUnits(SVGLength.SVG_LENGTHTYPE_PX);
            image.Height.BaseVal.ConvertToSpecifiedUnits(SVGLength.SVG_LENGTHTYPE_PX);
            image.Width.BaseVal.Value = 96;
            image.Height.BaseVal.Value = 64;
            image.X.BaseVal.Value = 20;
            image.Y.BaseVal.Value = 120;
            image.SetAttribute("filter", "url(#partial-desaturate)");
            svgRoot.AppendChild(image);

            // ------------------------------------------------------------
            // 4. Save the modified SVG
            // ------------------------------------------------------------
            const string outputFile = "output.svg";
            document.Save(outputFile);
            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
