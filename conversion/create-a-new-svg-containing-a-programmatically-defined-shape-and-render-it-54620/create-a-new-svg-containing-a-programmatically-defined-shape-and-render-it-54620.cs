// Task: Create a new SVG containing a programmatically defined shape and render it to a BMP image file; save
//       the resulting artifact to a local file.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Image;
using ImageFormat = Aspose.Svg.Rendering.Image.ImageFormat;

class Program
{
    static void Main()
    {
        // Define a simple SVG markup with a single red circle.
        const string svgContent = @"<?xml version=""1.0"" encoding=""UTF-8""?>
<svg xmlns=""http://www.w3.org/2000/svg"" width=""200"" height=""200"">
  <circle cx=""100"" cy=""100"" r=""80"" fill=""red"" />
</svg>";

        // Write the SVG markup to a temporary file.
        const string svgPath = "temp.svg";
        File.WriteAllText(svgPath, svgContent);

        // Load the SVG document from the temporary file.
        using (SVGDocument document = new SVGDocument(svgPath))
        {
            // Prepare rendering options for BMP output.
            var renderOptions = new ImageRenderingOptions(ImageFormat.Bmp);

            // Create an ImageDevice that writes the rendered bitmap to a file.
            using (IDevice device = new ImageDevice(renderOptions, "output.bmp"))
            {
                // Render the SVG document to the BMP device.
                document.RenderTo(device);
            }
        }

        // Inform the user about the generated file.
        Console.WriteLine("Saved output.bmp");
    }
}
