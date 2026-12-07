// Task: Apply the combined filter to a text element and save the edited SVG; ensure a complete filter in
//       defs is referenced by a visible shape or a locally sourced image, then save the SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Filters;
using Aspose.Svg.DataTypes;

class Program
{
    static void Main()
    {
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        using (SVGDocument document = new SVGDocument())
        {
            SVGSVGElement svg = document.RootElement;

            // -------------------------------------------------
            // 1. Define a filter with multiple primitives in <defs>
            // -------------------------------------------------
            SVGDefsElement defs = (SVGDefsElement)document.CreateElementNS(SvgNamespace, "defs");
            svg.AppendChild(defs);

            // <filter id="combined">
            SVGFilterElement filter = (SVGFilterElement)document.CreateElementNS(SvgNamespace, "filter");
            filter.Id = "combined";
            filter.SetAttribute("x", "-20px");
            filter.SetAttribute("y", "-20px");
            filter.SetAttribute("width", "200px");
            filter.SetAttribute("height", "200px");
            defs.AppendChild(filter);

            // <feGaussianBlur in="SourceGraphic" stdDeviation="2" result="blurResult"/>
            SVGFEGaussianBlurElement blur = (SVGFEGaussianBlurElement)document.CreateElementNS(SvgNamespace, "feGaussianBlur");
            blur.In1.BaseVal = "SourceGraphic";
            blur.StdDeviationX.BaseVal = 2;
            blur.StdDeviationY.BaseVal = 2;
            blur.SetAttribute("result", "blurResult");
            filter.AppendChild(blur);

            // <feColorMatrix in="blurResult" type="saturate" values="1.5"/>
            SVGFEColorMatrixElement colorMatrix = (SVGFEColorMatrixElement)document.CreateElementNS(SvgNamespace, "feColorMatrix");
            colorMatrix.In1.BaseVal = "blurResult";
            colorMatrix.SetAttribute("type", "saturate");
            colorMatrix.SetAttribute("values", "1.5");
            filter.AppendChild(colorMatrix);

            // -------------------------------------------------
            // 2. Add a text element that uses the filter
            // -------------------------------------------------
            SVGTextElement text = (SVGTextElement)document.CreateElementNS(SvgNamespace, "text");
            text.Style.FontSize = "4em";
            text.SetAttribute("x", "20px");
            text.SetAttribute("y", "100px");
            text.SetAttribute("fill", "CornflowerBlue");
            text.TextContent = "Filtered Text";
            text.SetAttribute("filter", "url(#combined)");
            svg.AppendChild(text);

            // -------------------------------------------------
            // 3. Add an image element that also references the filter
            //    (ensures the filter is attached to a visible shape)
            // -------------------------------------------------
            SVGImageElement image = (SVGImageElement)document.CreateElementNS(SvgNamespace, "image");
            image.Href.BaseVal = "image.png";
            image.Width.BaseVal.ConvertToSpecifiedUnits(SVGLength.SVG_LENGTHTYPE_PX);
            image.Height.BaseVal.ConvertToSpecifiedUnits(SVGLength.SVG_LENGTHTYPE_PX);
            image.Width.BaseVal.Value = 200;
            image.Height.BaseVal.Value = 150;
            image.X.BaseVal.Value = 20;
            image.Y.BaseVal.Value = 150;
            image.SetAttribute("filter", "url(#combined)");
            svg.AppendChild(image);

            // -------------------------------------------------
            // 4. Save the edited SVG
            // -------------------------------------------------
            const string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
