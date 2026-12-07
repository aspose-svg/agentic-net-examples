// Task: Generate an image stencil from a JPG file using color quantization and save the stencil as SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;
using Aspose.Svg.Drawing;

class Program
{
    static void Main()
    {
        // Input raster image (JPG) located in the working directory
        const string inputFile = "image.jpg";

        // Create an ImageVectorizer instance
        var vectorizer = new ImageVectorizer();

        // Configure color quantization, path builder, and stencil effect
        vectorizer.Configuration.PathBuilder = new BezierPathBuilder
        {
            TraceSmoother = new ImageTraceSmoother(1),
            ErrorThreshold = 30,
            MaxIterations = 30
        };
        vectorizer.Configuration.ColorsLimit = 8; // limit number of colors
        vectorizer.Configuration.Stencil = new StencilConfiguration
        {
            Type = StencilType.MonoColor,
            Color = Color.FromRgb(0, 0, 0) // black stencil lines
        };

        // Vectorize the JPG and obtain an SVG document
        using SVGDocument document = vectorizer.Vectorize(inputFile);

        // Save the resulting stencil SVG
        const string outputFile = "stencil.svg";
        document.Save(outputFile);

        Console.WriteLine($"Saved {outputFile}");
    }
}
