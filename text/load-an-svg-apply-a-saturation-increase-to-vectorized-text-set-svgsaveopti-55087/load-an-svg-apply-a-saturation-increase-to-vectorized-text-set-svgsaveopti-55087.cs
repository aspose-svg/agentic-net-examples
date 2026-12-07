// Task: Load an SVG, apply a saturation increase to vectorized text, set SVGSaveOptions.VectorizeText to
//       true for SVGDocument.Save, and save the saturated SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Saving;

class Program
{
    static void Main()
    {
        // Input and output file names (relative to the working directory)
        const string inputFile = "text.svg";
        const string outputFile = "saturated_vectorized.svg";

        // Load the existing SVG document
        using (SVGDocument document = new SVGDocument(inputFile))
        {
            // ------------------------------------------------------------
            // Create a <filter> that increases saturation (saturate factor = 2)
            // ------------------------------------------------------------
            // Create <filter> element
            var filter = document.CreateElementNS("http://www.w3.org/2000/svg", "filter");
            filter.SetAttribute("id", "saturateFilter");

            // Create <feColorMatrix> element with type="saturate" and values="2"
            var feColorMatrix = document.CreateElementNS("http://www.w3.org/2000/svg", "feColorMatrix");
            feColorMatrix.SetAttribute("type", "saturate");
            feColorMatrix.SetAttribute("values", "2");

            // Assemble the filter
            filter.AppendChild(feColorMatrix);

            // Ensure a <defs> element exists; create one if necessary
            var defsCollection = document.RootElement.GetElementsByTagName("defs");
            SVGElement defs;
            if (defsCollection.Length > 0)
            {
                defs = defsCollection[0] as SVGElement;
            }
            else
            {
                defs = (SVGElement)document.CreateElementNS("http://www.w3.org/2000/svg", "defs");
                document.RootElement.AppendChild(defs);
            }

            // Append the filter to <defs>
            defs.AppendChild(filter);

            // ------------------------------------------------------------
            // Apply the filter to the whole SVG (affects the text after vectorization)
            // ------------------------------------------------------------
            document.RootElement.SetAttribute("filter", "url(#saturateFilter)");

            // ------------------------------------------------------------
            // Save the document with text vectorization enabled
            // ------------------------------------------------------------
            var saveOptions = new SVGSaveOptions
            {
                VectorizeText = true
            };

            document.Save(outputFile, saveOptions);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
