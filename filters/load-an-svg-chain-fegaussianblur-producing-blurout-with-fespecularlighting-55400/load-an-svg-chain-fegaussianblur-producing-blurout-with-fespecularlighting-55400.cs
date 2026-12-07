// Task: Load an SVG, chain feGaussianBlur producing blurOut with feSpecularLighting consuming blurOut and
//       containing a fePointLight, apply to a shape, and save; ensure a complete filter in defs is
//       referenced by a visible shape or a locally sourced image, then save the SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // Path to the SVG that will be loaded and modified
        const string inputPath = "input.svg";
        const string outputPath = "output.svg";

        // SVG namespace URI used for creating new elements
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Load the existing SVG document
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // -----------------------------------------------------------------
            // 1. Ensure a <defs> element exists (create if missing)
            // -----------------------------------------------------------------
            Element defs = document.QuerySelector("defs");
            if (defs == null)
            {
                defs = document.CreateElementNS(SvgNamespace, "defs");
                document.RootElement.AppendChild(defs);
            }

            // -----------------------------------------------------------------
            // 2. Create a filter that chains feGaussianBlur -> feSpecularLighting
            // -----------------------------------------------------------------
            // <filter id="myFilter">
            var filter = (SVGFilterElement)document.CreateElementNS(SvgNamespace, "filter");
            filter.Id = "myFilter";
            defs.AppendChild(filter);

            // <feGaussianBlur in="SourceAlpha" stdDeviation="5 5" result="blurOut"/>
            var blur = (SVGFEGaussianBlurElement)document.CreateElementNS(SvgNamespace, "feGaussianBlur");
            blur.In1.BaseVal = "SourceAlpha";
            blur.Result.BaseVal = "blurOut";
            blur.SetStdDeviation(5f, 5f);
            filter.AppendChild(blur);

            // <feSpecularLighting in="blurOut" result="light" specularExponent="30" lighting-color="#ddd">
            var specular = document.CreateElementNS(SvgNamespace, "feSpecularLighting");
            specular.SetAttribute("in", "blurOut");
            specular.SetAttribute("result", "light");
            specular.SetAttribute("specularExponent", "30");
            specular.SetAttribute("lighting-color", "#ddd");
            filter.AppendChild(specular);

            //   <fePointLight x="70" y="70" z="150"/>
            var pointLight = document.CreateElementNS(SvgNamespace, "fePointLight");
            pointLight.SetAttribute("x", "70");
            pointLight.SetAttribute("y", "70");
            pointLight.SetAttribute("z", "150");
            specular.AppendChild(pointLight);

            // -----------------------------------------------------------------
            // 3. Apply the filter to a visible shape (use the first rectangle)
            // -----------------------------------------------------------------
            Element shape = document.QuerySelector("rect");
            if (shape == null)
                throw new InvalidOperationException("No <rect> element found to apply the filter.");

            shape.SetAttribute("filter", "url(#myFilter)");

            // -----------------------------------------------------------------
            // 4. Save the modified SVG
            // -----------------------------------------------------------------
            document.Save(outputPath);
        }

        Console.WriteLine("Saved " + outputPath);
    }
}
