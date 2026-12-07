// Task: Load an SVG, apply a contrast filter to vectorized text, set SVGSaveOptions.VectorizeText to true
//       for SVGDocument.Save, and save the high-contrast SVG.

// Program.cs
using System;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Load the SVG that contains text elements.
        using (SVGDocument document = new SVGDocument("text.svg"))
        {
            // ------------------------------------------------------------
            // 1. Create a contrast filter (feComponentTransfer with slope=2)
            // ------------------------------------------------------------
            var filterBuilder = new SVGFilterElementBuilder();
            filterBuilder.Id("contrastFilter"); // give the filter an id
            // Build the <filter> element and attach it to the document.
            var filter = filterBuilder.Build(document);
            document.RootElement.AppendChild(filter);

            // Create <feComponentTransfer> element.
            var feComponentTransfer = document.CreateElementNS(
                "http://www.w3.org/2000/svg", "feComponentTransfer");
            // Create <feFuncR>, <feFuncG>, <feFuncB> with linear slope=2 (increase contrast).
            foreach (string channel in new[] { "R", "G", "B" })
            {
                var feFunc = document.CreateElementNS(
                    "http://www.w3.org/2000/svg", $"feFunc{channel}");
                feFunc.SetAttribute("type", "linear");
                feFunc.SetAttribute("slope", "2"); // 200 % contrast
                feComponentTransfer.AppendChild(feFunc);
            }
            // Append the primitive to the filter.
            filter.AppendChild(feComponentTransfer);

            // ------------------------------------------------------------
            // 2. Apply the filter to the text element(s).
            // ------------------------------------------------------------
            // Find a text element by its id (e.g., "title").
            var textElement = document.GetElementById("title") as SVGTextElement;
            if (textElement != null)
            {
                // Reference the filter we just created.
                textElement.SetAttribute("filter", "url(#contrastFilter)");
            }

            // ------------------------------------------------------------
            // 3. Save the document with text vectorization enabled.
            // ------------------------------------------------------------
            var saveOptions = new SVGSaveOptions
            {
                VectorizeText = true
            };
            string outputPath = "high_contrast.svg";
            document.Save(outputPath, saveOptions);

            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
