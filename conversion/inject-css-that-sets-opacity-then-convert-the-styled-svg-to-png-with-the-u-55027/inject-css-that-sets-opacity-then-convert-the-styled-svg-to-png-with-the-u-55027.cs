// Task: Inject CSS that sets opacity, then convert the styled SVG to PNG with the updated styling applied;
//       save the resulting artifact to a local file.

using System;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Converters;

class Program
{
    static void Main()
    {
        // Load the source SVG file (input.svg must exist in the working directory)
        using var document = new SVGDocument("input.svg");

        // Inject CSS that sets opacity for the whole document.
        // Adding a style attribute to the root <svg> element applies the rule to all descendants.
        document.RootElement.SetAttribute("style", "opacity:0.5;");

        // Prepare PNG conversion options (default format is PNG)
        var pngOptions = new ImageSaveOptions();

        // Convert the modified SVG to PNG and save the result
        Converter.ConvertSVG(document, pngOptions, "output.png");

        Console.WriteLine("Saved output.png");
    }
}
