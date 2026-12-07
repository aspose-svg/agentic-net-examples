// Task: Insert an <image> with a base64 PNG, set preserveAspectRatio, and save to a file.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Read a PNG file and keep its bytes for base‑64 embedding
        byte[] pngData = File.ReadAllBytes("image.png");

        // Create a new empty SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Build an <image> element with the base64 data and set preserveAspectRatio
            SVGImageElement imageElement = new SVGImageElementBuilder()
                .HrefBase64FromBytes(pngData, "image/png")                     // embed the PNG
                .SetPreserveAspectRatio(AspectRatioAlign.XMidYMid, AspectRatioScaling.Meet) // preserve aspect ratio
                .Build(document);                                             // create the element

            // Optionally give the image a size and position
            imageElement.SetAttribute("x", "0");
            imageElement.SetAttribute("y", "0");
            imageElement.SetAttribute("width", "200");
            imageElement.SetAttribute("height", "200");

            // Append the image to the root <svg> element
            document.RootElement.AppendChild(imageElement);

            // Save the resulting SVG file
            document.Save("output.svg");
        }

        Console.WriteLine("Saved output.svg");
    }
}
