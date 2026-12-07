// Task: Load an SVG, apply a mask to a text element, set SVGSaveOptions.VectorizeText to true for
//       SVGDocument.Save, and save the masked SVG.

// Program.cs
using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Saving;
using Aspose.Svg.Services;

class Program
{
    static void Main()
    {
        // Prepare a configuration that points to the system fonts folder
        using (Configuration cfg = new Configuration())
        {
            cfg.GetService<IUserAgentService>()
               .FontsSettings
               .SetFontsLookupFolder(Environment.GetFolderPath(Environment.SpecialFolder.Fonts));

            // Load the SVG that contains a text element (text.svg)
            using (SVGDocument document = new SVGDocument("text.svg", cfg))
            {
                // ------------------------------------------------------------
                // 1. Create a mask element with an id attribute
                // ------------------------------------------------------------
                var maskBuilder = new SVGMaskElementBuilder()
                                      .Id("myMask");

                // Build the mask element and add it to the document root
                var maskElement = maskBuilder.Build(document);
                document.RootElement.AppendChild(maskElement);

                // Add a partially covering white rectangle to the mask
                const string SvgNamespace = "http://www.w3.org/2000/svg";
                var rect = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");
                rect.SetAttribute("x", "0");
                rect.SetAttribute("y", "0");
                rect.SetAttribute("width", "50%");   // only half of the text area is white
                rect.SetAttribute("height", "100%");
                rect.SetAttribute("fill", "white");
                maskElement.AppendChild(rect);

                // ------------------------------------------------------------
                // 2. Apply the mask to the desired text element
                // ------------------------------------------------------------
                // The sample SVG contains a text element with id="title"
                var textElement = document.GetElementById("title") as SVGTextElement;
                if (textElement == null)
                    throw new InvalidOperationException("Text element with id 'title' not found.");

                // Set the mask attribute (mask="url(#myMask)")
                textElement.SetAttribute("mask", "url(#myMask)");

                // ------------------------------------------------------------
                // 3. Save the document with text vectorization enabled
                // ------------------------------------------------------------
                var saveOptions = new SVGSaveOptions
                {
                    VectorizeText = true
                };
                document.Save("masked_vectorized.svg", saveOptions);
            }
        }

        Console.WriteLine("Saved masked_vectorized.svg");
    }
}
