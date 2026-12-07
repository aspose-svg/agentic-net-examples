// Task: Create a filter with height attribute set to 0.8 to limit vertical area, then save SVG; ensure a
//       complete filter in defs is referenced by a visible shape or a locally sourced image, then save the
//       SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // -------------------------------------------------
        // 1. Create a document that only defines the filter
        // -------------------------------------------------
        using (SVGDocument doc1 = new SVGDocument())
        {
            // Root <svg> element
            SVGSVGElement svg = doc1.RootElement;

            // <defs> container
            SVGDefsElement defs = (SVGDefsElement)doc1.CreateElementNS(SvgNamespace, "defs");
            svg.AppendChild(defs);

            // <filter> with height = 0.8 (limits vertical area)
            SVGFilterElement filter = (SVGFilterElement)doc1.CreateElementNS(SvgNamespace, "filter");
            filter.Id = "myFilter";
            filter.SetAttribute("height", "0.8");

            // Add a Gaussian blur primitive so the filter is not empty
            SVGFEGaussianBlurElement blur = (SVGFEGaussianBlurElement)doc1.CreateElementNS(SvgNamespace, "feGaussianBlur");
            blur.In1.BaseVal = "SourceGraphic";
            blur.StdDeviationX.BaseVal = 3;
            blur.StdDeviationY.BaseVal = 3;
            filter.AppendChild(blur);

            defs.AppendChild(filter);

            // Save the document containing only the filter definition
            string path1 = "filter-only.svg";
            doc1.Save(path1);
            Console.WriteLine($"Saved {path1}");
        }

        // -------------------------------------------------
        // 2. Create a document that references the filter
        // -------------------------------------------------
        using (SVGDocument doc2 = new SVGDocument())
        {
            // Root <svg> element
            SVGSVGElement svg = doc2.RootElement;

            // <defs> container
            SVGDefsElement defs = (SVGDefsElement)doc2.CreateElementNS(SvgNamespace, "defs");
            svg.AppendChild(defs);

            // Same <filter> definition as before, with a blur primitive
            SVGFilterElement filter = (SVGFilterElement)doc2.CreateElementNS(SvgNamespace, "filter");
            filter.Id = "myFilter";
            filter.SetAttribute("height", "0.8");

            SVGFEGaussianBlurElement blur = (SVGFEGaussianBlurElement)doc2.CreateElementNS(SvgNamespace, "feGaussianBlur");
            blur.In1.BaseVal = "SourceGraphic";
            blur.StdDeviationX.BaseVal = 3;
            blur.StdDeviationY.BaseVal = 3;
            filter.AppendChild(blur);

            defs.AppendChild(filter);

            // A visible rectangle that uses the filter
            SVGRectElement rect = (SVGRectElement)doc2.CreateElementNS(SvgNamespace, "rect");
            rect.SetAttribute("x", "10");
            rect.SetAttribute("y", "10");
            rect.SetAttribute("width", "120");
            rect.SetAttribute("height", "80");
            rect.SetAttribute("fill", "orange");
            rect.SetAttribute("filter", "url(#myFilter)");
            svg.AppendChild(rect);

            // A locally sourced image that also uses the filter
            SVGImageElement image = (SVGImageElement)doc2.CreateElementNS(SvgNamespace, "image");
            image.Href.BaseVal = "image.png";               // local raster image
            image.Width.BaseVal.Value = 96;                 // set size
            image.Height.BaseVal.Value = 64;
            image.X.BaseVal.Value = 150;                    // position next to the rectangle
            image.Y.BaseVal.Value = 10;
            image.SetAttribute("filter", "url(#myFilter)");
            svg.AppendChild(image);

            // Save the document where the filter is actually applied
            string path2 = "filter-referenced.svg";
            doc2.Save(path2);
            Console.WriteLine($"Saved {path2}");
        }
    }
}
