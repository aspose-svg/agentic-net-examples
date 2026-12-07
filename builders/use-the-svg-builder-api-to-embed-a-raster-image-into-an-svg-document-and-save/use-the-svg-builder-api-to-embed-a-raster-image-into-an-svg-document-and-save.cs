// Task: Use the SVG Builder API to embed a raster image into an SVG document and save.

// Program.cs
using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new empty SVG document
        using var document = new SVGDocument();

        // Read the raster image and create a data URI
        string imagePath = "image.png";
        byte[] imageBytes = File.ReadAllBytes(imagePath);
        string dataUri = $"data:image/png;base64,{Convert.ToBase64String(imageBytes)}";

        // Build the root <svg> element, set its size and embed the raster image
        new SVGSVGElementBuilder()
            .WithXlink()
            .Width(400).Height(300)                     // canvas size
            .AddImage(img => img
                .Href(dataUri)                          // embed image data
                .X(0).Y(0)                              // position at the top‑left corner
                .Width(400).Height(300))                // image dimensions
            .Build(document.RootElement);               // attach to the document

        // Save the resulting SVG
        document.Save("output.svg");
        Console.WriteLine("Saved output.svg");
    }
}
