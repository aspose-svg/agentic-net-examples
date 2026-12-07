// Task: Load an SVG, add a <style> block defining text baseline shift 10 and export to JPG; first save the
//       outlined document with SVGSaveOptions.VectorizeText, then render the outlined document to a local
//       JPEG file.

// Program.cs
using System;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Converters;
using Aspose.Svg.Rendering.Image;

class Program
{
    static void Main()
    {
        // Load the source SVG file.
        using var sourceDoc = new SVGDocument("input.svg");

        // Create a <style> element that sets a baseline shift of 10 px for all text.
        var styleElement = sourceDoc.CreateElementNS("http://www.w3.org/2000/svg", "style");
        styleElement.TextContent = "text { baseline-shift: 10px; }";

        // Append the style element to the root <svg> element.
        sourceDoc.DocumentElement?.AppendChild(styleElement);

        // Save the document with text vectorized (converted to paths).
        var vectorizeOptions = new SVGSaveOptions
        {
            VectorizeText = true // outline text
        };
        sourceDoc.Save("outlined.svg", vectorizeOptions);

        // Load the outlined SVG (now containing only paths).
        using var outlinedDoc = new SVGDocument("outlined.svg");

        // Prepare image save options for JPEG output.
        var imageOptions = new ImageSaveOptions(ImageFormat.Jpeg);

        // Convert the outlined SVG to a JPEG file.
        Converter.ConvertSVG(outlinedDoc, imageOptions, "output.jpg");

        Console.WriteLine("Saved outlined.svg and output.jpg");
    }
}
