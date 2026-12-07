// Task: Load an SVG document, inspect markup to list embedded image URIs, and write them to a text file.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        const string sourceSvg = "source.svg";
        const string outputTxt = "image-uris.txt";

        // Create an SVG document that embeds image.png as a base64 data URI
        using (SVGDocument doc = new SVGDocument())
        {
            // Build an <image> element with a base64‑encoded href
            SVGImageElement imageElement = new SVGImageElementBuilder()
                .HrefBase64FromFile("image.png")
                .Build(doc) as SVGImageElement;

            // Set explicit width and height
            imageElement.Width.BaseVal.Value = 96f;
            imageElement.Height.BaseVal.Value = 64f;

            // Append the image to the root <svg> element
            doc.RootElement.AppendChild(imageElement);

            // Save the SVG to a file
            doc.Save(sourceSvg);
        }

        // Load the SVG document and collect image URIs
        using (SVGDocument document = new SVGDocument(sourceSvg))
        {
            var imageElements = document.QuerySelectorAll("image");
            var uris = new List<string>();

            foreach (Element element in imageElements)
            {
                if (element is SVGImageElement img)
                {
                    uris.Add(img.Href.BaseVal);
                }
            }

            // Write the URIs to a text file (one per line)
            File.WriteAllLines(outputTxt, uris);
        }

        Console.WriteLine($"Saved {outputTxt}");
    }
}
