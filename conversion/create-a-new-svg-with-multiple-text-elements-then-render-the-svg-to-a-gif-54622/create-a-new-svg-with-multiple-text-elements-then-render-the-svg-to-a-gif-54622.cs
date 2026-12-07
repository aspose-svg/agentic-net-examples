// Task: Create a new SVG with multiple text elements, then render the SVG to a GIF file; save the resulting
//       artifact to a local file.

// Program.cs
using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Image;
using Aspose.Svg.Saving;

class Program
{
    static void Main()
    {
        // 1. Prepare SVG markup with several text elements.
        string svgContent = @"
<svg xmlns='http://www.w3.org/2000/svg' width='400' height='200'>
  <text x='20' y='40' font-family='Arial' font-size='24' fill='black'>First line</text>
  <text x='20' y='80' font-family='Arial' font-size='24' fill='blue'>Second line</text>
  <text x='20' y='120' font-family='Arial' font-size='24' fill='green'>Third line</text>
</svg>";

        // 2. Save the SVG markup to a temporary file.
        const string svgPath = "temp.svg";
        File.WriteAllText(svgPath, svgContent);

        // 3. Load the SVG document.
        using (SVGDocument document = new SVGDocument(svgPath))
        {
            // 4. Prepare image save options for GIF format.
            ImageSaveOptions saveOptions = new ImageSaveOptions(ImageFormat.Gif);

            // 5. Create an image device that will write the GIF file.
            const string gifPath = "output.gif";
            using (ImageDevice device = new ImageDevice(saveOptions, gifPath))
            {
                // 6. Render the SVG document to the GIF device.
                using (SvgRenderer renderer = new SvgRenderer())
                {
                    renderer.Render(device, document);
                }
            }
        }

        Console.WriteLine("Saved output.gif");
    }
}
