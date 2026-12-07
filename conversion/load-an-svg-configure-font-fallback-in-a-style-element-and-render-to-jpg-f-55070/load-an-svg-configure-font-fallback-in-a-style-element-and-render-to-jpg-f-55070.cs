// Task: Load an SVG, configure font fallback in a <style> element and render to JPG; first save the outlined
//       document with SVGSaveOptions.VectorizeText, then render the outlined document to a local JPEG file.

// Program.cs
using System;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Image;

class Program
{
    static void Main()
    {
        // Load the source SVG.
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Create a <style> element that defines a font‑family fallback list.
            var styleElement = document.CreateElementNS("http://www.w3.org/2000/svg", "style");
            styleElement.TextContent = "text { font-family: 'MyFont', Arial, sans-serif; }";

            // Append the style element to the root <svg>.
            document.RootElement.AppendChild(styleElement);

            // Save the document with text vectorized (converted to paths).
            var svgSaveOptions = new SVGSaveOptions
            {
                VectorizeText = true               // outline all text
            };
            const string outlinedPath = "outlined.svg";
            document.Save(outlinedPath, svgSaveOptions);
            Console.WriteLine($"Saved {outlinedPath}");
        }

        // Load the outlined SVG for raster rendering.
        using (SVGDocument outlinedDoc = new SVGDocument("outlined.svg"))
        {
            // Configure image save options for JPEG output.
            var imgSaveOptions = new ImageSaveOptions(ImageFormat.Jpeg);

            // Create an ImageDevice that writes directly to a JPEG file.
            using (var device = new ImageDevice(imgSaveOptions, "output.jpg"))
            {
                // Render the SVG document to the JPEG device.
                var renderer = new SvgRenderer();
                renderer.Render(device, TimeSpan.FromSeconds(30), outlinedDoc);
            }

            Console.WriteLine("Saved output.jpg");
        }
    }
}
