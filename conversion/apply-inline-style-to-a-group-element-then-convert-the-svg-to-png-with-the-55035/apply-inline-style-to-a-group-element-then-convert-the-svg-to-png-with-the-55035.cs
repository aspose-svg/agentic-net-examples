// Task: Apply inline style to a group element, then convert the SVG to PNG with the updated styling applied;
//       save the resulting artifact to a local file.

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
        // Load the existing SVG file.
        using var document = new SVGDocument("input.svg");

        // Locate the group element by its id (e.g., "shapesGroup").
        // The DOM API provides GetElementById for this purpose.
        var group = document.GetElementById("shapesGroup") as SVGGElement;
        if (group == null)
        {
            throw new InvalidOperationException("Group element with id 'shapesGroup' not found.");
        }

        // Apply an inline style to the group. This style will override any
        // external CSS rules for the elements inside the group.
        group.SetAttribute("style", "fill: #FFCCCC; stroke: #333333; stroke-width: 2;");

        // Prepare PNG conversion options (default format is PNG).
        var saveOptions = new ImageSaveOptions(ImageFormat.Png);

        // Convert the modified SVG to PNG.
        Converter.ConvertSVG(document, saveOptions, "output.png");

        Console.WriteLine("Saved output.png");
    }
}
