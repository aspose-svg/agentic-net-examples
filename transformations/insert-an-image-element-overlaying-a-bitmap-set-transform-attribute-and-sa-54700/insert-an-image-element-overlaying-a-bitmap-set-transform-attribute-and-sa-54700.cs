// Task: Insert an <image> element overlaying a bitmap, set transform attribute, and save to a file.

// Program.cs
// Inserts an <image> element that overlays a bitmap, applies a transform, and saves the SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.DataTypes;

class Program
{
    static void Main()
    {
        // SVG namespace URI
        const string SvgNs = "http://www.w3.org/2000/svg";

        // Path to the raster image that will be embedded.
        // The file exists in the working directory (e.g., image.png).
        string imagePath = "image.png";

        // Create a new SVG document.
        using (SVGDocument document = new SVGDocument())
        {
            // Root <svg> element.
            SVGSVGElement svgRoot = document.RootElement;

            // -----------------------------------------------------------------
            // Create the <image> element.
            // -----------------------------------------------------------------
            SVGImageElement imageElement = (SVGImageElement)document.CreateElementNS(SvgNs, "image");

            // Set the image reference (href), position and size.
            imageElement.SetAttribute("href", imagePath);   // reference the bitmap
            imageElement.SetAttribute("x", "0");            // left edge
            imageElement.SetAttribute("y", "0");            // top edge
            imageElement.SetAttribute("width", "96");       // bitmap width
            imageElement.SetAttribute("height", "64");      // bitmap height

            // -----------------------------------------------------------------
            // Apply a transformation to the image.
            // Here we translate the image by (20,30) using a matrix.
            // -----------------------------------------------------------------
            SVGMatrix matrix = svgRoot.CreateSVGMatrix();   // identity matrix
            matrix = matrix.Translate(20f, 30f);            // translate by (20,30)

            string transformAttr = $"matrix({matrix.A},{matrix.B},{matrix.C},{matrix.D},{matrix.E},{matrix.F})";
            imageElement.SetAttribute("transform", transformAttr);

            // Append the <image> element so it appears over the bitmap.
            svgRoot.AppendChild(imageElement);

            // Save the resulting SVG.
            string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
