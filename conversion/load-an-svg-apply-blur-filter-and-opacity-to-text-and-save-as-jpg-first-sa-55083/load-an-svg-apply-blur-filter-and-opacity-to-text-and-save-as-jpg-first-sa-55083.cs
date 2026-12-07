// Task: Load an SVG, apply blur filter and opacity to text and save as JPG; first save the outlined document
//       with SVGSaveOptions.VectorizeText, then render the outlined document to a local JPEG file.

using System;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Image;
using Aspose.Svg.Filters;
using Aspose.Svg.Drawing;

class Program
{
    static void Main()
    {
        // Input and output file names (relative to the working directory)
        const string inputSvg = "input.svg";
        const string outlinedSvg = "outlined.svg";
        const string outputJpg = "output.jpg";

        // SVG namespace URI
        const string svgNs = "http://www.w3.org/2000/svg";

        // Load the existing SVG document
        using (SVGDocument document = new SVGDocument(inputSvg))
        {
            // ------------------------------------------------------------
            // 1. Create a Gaussian blur filter and add it to the <defs>
            // ------------------------------------------------------------
            // Find (or create) the <defs> element
            var defs = (SVGDefsElement)document.CreateElementNS(svgNs, "defs");
            document.RootElement.AppendChild(defs);

            // <filter id="blurFilter">
            var filter = (SVGFilterElement)document.CreateElementNS(svgNs, "filter");
            filter.Id = "blurFilter";
            defs.AppendChild(filter);

            // <feGaussianBlur stdDeviation="5 5" in="SourceGraphic"/>
            var blur = (SVGFEGaussianBlurElement)document.CreateElementNS(svgNs, "feGaussianBlur");
            blur.In1.BaseVal = "SourceGraphic";
            blur.SetStdDeviation(5f, 5f);
            filter.AppendChild(blur);

            // ------------------------------------------------------------
            // 2. Apply the filter and opacity to the text element
            // ------------------------------------------------------------
            // Locate the text element by its ID (assumes it exists)
            var textElement = document.GetElementById("text1") as SVGTextElement;
            if (textElement == null)
                throw new InvalidOperationException("Text element with ID 'text1' not found.");

            // Apply filter and opacity
            textElement.SetAttribute("filter", "url(#blurFilter)");
            textElement.SetAttribute("opacity", "0.5");

            // ------------------------------------------------------------
            // 3. Save the document with text vectorized (outlined)
            // ------------------------------------------------------------
            var svgSaveOptions = new SVGSaveOptions
            {
                VectorizeText = true // Convert text nodes to path outlines
            };
            document.Save(outlinedSvg, svgSaveOptions);
        }

        // ------------------------------------------------------------
        // 4. Render the outlined SVG to a JPEG image
        // ------------------------------------------------------------
        using (SVGDocument outlinedDoc = new SVGDocument(outlinedSvg))
        {
            // Configure JPEG output options
            var imageOptions = new ImageSaveOptions(ImageFormat.Jpeg)
            {
                // JPEG does not support transparency; use a white background
                BackgroundColor = System.Drawing.Color.White
            };

            // Create an image device that writes directly to a file
            using (var device = new ImageDevice(imageOptions, outputJpg))
            {
                // Render the SVG document to the device
                var renderer = new SvgRenderer();
                renderer.Render(device, TimeSpan.FromSeconds(30), outlinedDoc);
            }
        }

        Console.WriteLine($"Saved {outputJpg}");
    }
}
