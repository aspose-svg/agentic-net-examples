// Task: Load a local SVG file, extract metadata element content and write to metadata.xml.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // -----------------------------------------------------------------
        // 1. Create a small SVG that contains a <metadata> element and save it.
        // -----------------------------------------------------------------
        const string sourceFile = "source.svg";
        const string svgNamespace = "http://www.w3.org/2000/svg";

        // SVG markup with realistic metadata content.
        string svgMarkup = @"<svg xmlns=""http://www.w3.org/2000/svg"" width=""200"" height=""200"">
  <metadata>
    <author>John Doe</author>
    <description>Sample SVG with metadata</description>
  </metadata>
  <rect width=""100"" height=""100"" fill=""blue""/>
</svg>";

        // Create the document from the string and save it as source.svg.
        using (SVGDocument doc = new SVGDocument(svgMarkup, "."))
        {
            doc.Save(sourceFile);
        }

        // -----------------------------------------------------------------
        // 2. Load the SVG file, locate the <metadata> element and extract its content.
        // -----------------------------------------------------------------
        using (SVGDocument document = new SVGDocument(sourceFile))
        {
            // Find the first <metadata> element using a CSS selector.
            Element metadata = document.QuerySelector("metadata");

            if (metadata == null)
            {
                Console.WriteLine("No <metadata> element was found.");
                return;
            }

            // Get the inner XML of the <metadata> element.
            string metadataContent = metadata.InnerHTML;

            // -----------------------------------------------------------------
            // 3. Write the extracted metadata to an XML file.
            // -----------------------------------------------------------------
            const string outputFile = "metadata.xml";
            File.WriteAllText(outputFile, metadataContent);

            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
