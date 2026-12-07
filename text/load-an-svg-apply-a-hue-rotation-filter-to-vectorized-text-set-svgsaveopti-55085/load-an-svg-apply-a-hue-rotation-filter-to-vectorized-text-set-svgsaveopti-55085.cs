// Task: Load an SVG, apply a hue rotation filter to vectorized text, set SVGSaveOptions.VectorizeText to
//       true for SVGDocument.Save, and save the hue-adjusted SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Filters;

class Program
{
    // SVG namespace URI used when creating elements via CreateElementNS
    private const string SvgNamespace = "http://www.w3.org/2000/svg";

    static void Main()
    {
        // Load the source SVG that contains text elements
        using (SVGDocument document = new SVGDocument("text.svg"))
        {
            // ------------------------------------------------------------
            // 1. Create a <filter> element with a hueRotate color matrix
            // ------------------------------------------------------------
            var filter = (SVGFilterElement)document.CreateElementNS(SvgNamespace, "filter");
            filter.Id = "hueRotateFilter";

            // Create the <feColorMatrix> primitive
            var feColorMatrix = (SVGFEColorMatrixElement)document.CreateElementNS(SvgNamespace, "feColorMatrix");
            feColorMatrix.In1.BaseVal = "SourceGraphic";
            feColorMatrix.SetAttribute("type", "hueRotate");
            feColorMatrix.SetAttribute("values", "150"); // rotate hue by 150 degrees

            // Assemble the filter
            filter.AppendChild(feColorMatrix);

            // ------------------------------------------------------------
            // 2. Ensure a <defs> element exists and add the filter to it
            // ------------------------------------------------------------
            var defsCollection = document.RootElement.GetElementsByTagName("defs");
            SVGDefsElement defs = null;
            if (defsCollection.Length > 0)
            {
                defs = defsCollection[0] as SVGDefsElement;
            }

            if (defs == null)
            {
                defs = (SVGDefsElement)document.CreateElementNS(SvgNamespace, "defs");
                document.RootElement.AppendChild(defs);
            }
            defs.AppendChild(filter);

            // ------------------------------------------------------------
            // 3. Apply the filter to all text elements (vectorized later)
            // ------------------------------------------------------------
            var textElements = document.RootElement.GetElementsByTagName("text");
            for (int i = 0; i < textElements.Length; i++)
            {
                var text = textElements[i] as SVGTextElement;
                if (text != null)
                {
                    // Apply the filter via the 'filter' attribute
                    text.SetAttribute("filter", $"url(#{filter.Id})");
                }
            }

            // ------------------------------------------------------------
            // 4. Save the document with text vectorization enabled
            // ------------------------------------------------------------
            var saveOptions = new SVGSaveOptions
            {
                VectorizeText = true
            };

            const string outputFile = "text_hue_vectorized.svg";
            document.Save(outputFile, saveOptions);
            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
