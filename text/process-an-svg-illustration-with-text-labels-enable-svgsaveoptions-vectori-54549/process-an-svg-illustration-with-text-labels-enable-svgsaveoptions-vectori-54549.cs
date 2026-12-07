// Task: Process an SVG illustration with text labels, enable SVGSaveOptions.VectorizeText, and export the
//       resulting SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Saving;

class Program
{
    static void Main()
    {
        // Load the SVG illustration that contains text labels.
        using var document = new SVGDocument("input.svg");

        // Configure save options to vectorize text (convert text to path elements).
        var saveOptions = new SVGSaveOptions
        {
            VectorizeText = true
        };

        // Save the processed SVG to a new file.
        document.Save("output.svg", saveOptions);

        // Inform the user about the generated file.
        Console.WriteLine("Saved output.svg");
    }
}
