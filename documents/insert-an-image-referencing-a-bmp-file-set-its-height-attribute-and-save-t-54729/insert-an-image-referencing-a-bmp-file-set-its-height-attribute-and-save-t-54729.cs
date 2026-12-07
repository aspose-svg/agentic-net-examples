// Task: Insert an <image> referencing a BMP file, set its height attribute, and save to a file.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // Create a new empty SVG document.
        using (SVGDocument document = new SVGDocument())
        {
            // Reference to the root <svg> element.
            var svgRoot = document.RootElement;

            // Create an <image> element that references the BMP file.
            const string SvgNamespace = "http://www.w3.org/2000/svg";
            SVGImageElement imageElement = (SVGImageElement)document.CreateElementNS(SvgNamespace, "image");

            // Set the href attribute to point to the BMP file.
            imageElement.SetAttribute("href", "image.bmp");

            // Set the height attribute (in pixels). Width is omitted as per the task.
            imageElement.SetAttribute("height", "120");

            // Append the image element to the SVG root.
            svgRoot.AppendChild(imageElement);

            // Save the modified SVG.
            string outputPath = "output.svg";
            document.Save(outputPath);

            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
