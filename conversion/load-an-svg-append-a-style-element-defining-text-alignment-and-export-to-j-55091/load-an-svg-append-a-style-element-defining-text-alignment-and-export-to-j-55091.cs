// Task: Load an SVG, append a <style> element defining text alignment and export to JPG; first save the
//       outlined document with SVGSaveOptions.VectorizeText, then render the outlined document to a local
//       JPEG file.

using System;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Image;
using Aspose.Svg.Dom;
using ImageFormat = Aspose.Svg.Rendering.Image.ImageFormat;

class Program
{
    static void Main()
    {
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // 1. Load the source SVG.
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // 2. Append a <style> element that defines text alignment and appearance.
            var style = (SVGStyleElement)document.CreateElementNS(SvgNamespace, "style");
            style.SetAttribute("type", "text/css");
            style.TextContent = "text { text-anchor: middle; fill: navy; font-size: 24px; }";
            document.RootElement.AppendChild(style);

            // 3. Adjust all <text> elements so they are centred within the 400‑wide canvas.
            var textNodes = document.RootElement.QuerySelectorAll("text");
            foreach (var node in textNodes)
            {
                if (node is Element textElement)
                {
                    textElement.SetAttribute("x", "200"); // canvas centre (400 / 2)
                }
            }

            // 4. Save the outlined version (text converted to <path>) using SVGSaveOptions.
            var svgSaveOptions = new SVGSaveOptions { VectorizeText = true };
            const string outlinedPath = "outlined.svg";
            document.Save(outlinedPath, svgSaveOptions);
            Console.WriteLine($"Saved outlined SVG as {outlinedPath}");
        }

        // 5. Load the outlined SVG.
        using (SVGDocument outlinedDoc = new SVGDocument("outlined.svg"))
        {
            // 6. Prepare an image device for JPEG output.
            var imgOptions = new ImageRenderingOptions(ImageFormat.Jpeg);
            using (var device = new ImageDevice(imgOptions, "output.jpg"))
            {
                // 7. Render the SVG to the JPEG device.
                using (var renderer = new SvgRenderer())
                {
                    renderer.Render(device, outlinedDoc);
                }
            }
        }

        Console.WriteLine("Saved output.jpg");
    }
}
