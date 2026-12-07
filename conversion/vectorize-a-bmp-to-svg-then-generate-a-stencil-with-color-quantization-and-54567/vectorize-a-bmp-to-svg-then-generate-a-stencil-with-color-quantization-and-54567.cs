// Task: Vectorize a BMP to SVG, then generate a stencil with color quantization and save SVG files.

// Program.cs
using System;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;
using Aspose.Svg.Drawing;

class Program
{
    static void Main()
    {
        // Input BMP file (present in the working directory)
        const string inputBmp = "image.bmp";

        // ------------------------------------------------------------
        // 1. Simple vectorization of the BMP (no special configuration)
        // ------------------------------------------------------------
        ImageVectorizer simpleVectorizer = new ImageVectorizer();
        using (SVGDocument simpleDoc = simpleVectorizer.Vectorize(inputBmp))
        {
            simpleDoc.Save("vectorized.svg");
        }
        Console.WriteLine("Saved vectorized.svg");

        // ------------------------------------------------------------
        // 2. Vectorization with colour quantization and a mono‑color stencil
        // ------------------------------------------------------------
        // Configure colour limit, stencil effect and a path builder for contours
        ImageVectorizerConfiguration stencilConfig = new ImageVectorizerConfiguration
        {
            ColorsLimit = 8,
            PathBuilder = new BezierPathBuilder
            {
                TraceSmoother = new ImageTraceSmoother(1),
                ErrorThreshold = 30,
                MaxIterations = 30
            },
            Stencil = new StencilConfiguration
            {
                Type = StencilType.MonoColor,
                Color = Color.FromRgb(0, 0, 0) // black
            }
        };

        // Initialise vectorizer with the above configuration
        ImageVectorizer stencilVectorizer = new ImageVectorizer(stencilConfig);
        using (SVGDocument stencilDoc = stencilVectorizer.Vectorize(inputBmp))
        {
            stencilDoc.Save("stencil.svg");
        }
        Console.WriteLine("Saved stencil.svg");
    }
}
