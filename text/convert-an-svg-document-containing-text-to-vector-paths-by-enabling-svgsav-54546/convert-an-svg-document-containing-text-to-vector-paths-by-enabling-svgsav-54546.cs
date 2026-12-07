// Task: Convert an SVG document containing text to vector paths by enabling SVGSaveOptions.VectorizeText and
//       save the SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Saving;

class Program
{
    static void Main()
    {
        // Load the SVG file that contains text elements.
        using (SVGDocument document = new SVGDocument("text.svg"))
        {
            // Enable text vectorization: each glyph will be saved as a <path>.
            SVGSaveOptions saveOptions = new SVGSaveOptions
            {
                VectorizeText = true
            };

            // Save the vectorized SVG to a new file.
            document.Save("text_vectorized.svg", saveOptions);
        }

        Console.WriteLine("Saved text_vectorized.svg");
    }
}
