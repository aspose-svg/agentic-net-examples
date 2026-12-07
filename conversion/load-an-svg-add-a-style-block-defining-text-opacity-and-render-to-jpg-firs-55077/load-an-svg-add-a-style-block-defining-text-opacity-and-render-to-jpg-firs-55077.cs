// Task: Load an SVG, add a <style> block defining text opacity and render to JPG; first save the outlined
//       document with SVGSaveOptions.VectorizeText, then render the outlined document to a local JPEG file.

using System;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Image;

class Program
{
    static void Main()
    {
        // Load the original SVG file.
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Create a <style> element that sets text opacity.
            var style = document.CreateElementNS("http://www.w3.org/2000/svg", "style");
            style.TextContent = "text { opacity: 0.5; }";

            // Append the style element to the root <svg>.
            document.DocumentElement.AppendChild(style);

            // Save the document with text vectorized (converted to paths).
            var saveOptions = new SVGSaveOptions
            {
                VectorizeText = true   // Convert all text nodes to path elements.
            };
            const string outlinedPath = "outlined.svg";
            document.Save(outlinedPath, saveOptions);
            Console.WriteLine($"Saved {outlinedPath}");
        }

        // Load the outlined SVG (text already converted to paths).
        using (SVGDocument outlinedDoc = new SVGDocument("outlined.svg"))
        {
            // Prepare image save options for JPEG output.
            var imgOptions = new ImageSaveOptions(ImageFormat.Jpeg);
            // Create an image device that writes to a JPEG file.
            using (var device = new ImageDevice(imgOptions, "output.jpg"))
            {
                // Render the SVG document to the JPEG device.
                var renderer = new SvgRenderer();
                renderer.Render(device, outlinedDoc);
            }
            Console.WriteLine("Saved output.jpg");
        }
    }
}
