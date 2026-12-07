// Task: Load SVG, convert an RGBA color to HSLA using the Color class, apply the new color, then save.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Drawing;

class Program
{
    static void Main()
    {
        // Load the SVG file from the working directory
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Select an element to recolor (e.g., the rectangle with id "rect1")
            Element target = document.QuerySelector("#rect1");
            if (target == null)
                throw new InvalidOperationException("Element with id 'rect1' not found.");

            // Parse an RGBA color string
            Color rgbaColor = Color.FromString("rgba(0, 119, 230, 0.35)");

            // Convert the RGBA color to HSLA components
            // Use the HSL model; the returned components contain hue, saturation, lightness
            IColorComponents hslaComponents = rgbaColor.Convert(ColorModel.Hsl);

            // Extract component values
            float hue = hslaComponents.Components.Length > 0 ? hslaComponents.Components[0] : 0f;
            float saturation = hslaComponents.Components.Length > 1 ? hslaComponents.Components[1] : 0f;
            float lightness = hslaComponents.Components.Length > 2 ? hslaComponents.Components[2] : 0f;
            float alpha = hslaComponents.Alpha;

            // Build an HSLA CSS color string from the components
            string hslaString = $"hsla({hue}, {saturation * 100}%, {lightness * 100}%, {alpha})";

            // Apply the new HSLA color to the element's fill attribute
            target.SetAttribute("fill", hslaString);

            // Save the modified SVG back to the working directory
            document.Save("output.svg");
        }

        Console.WriteLine("Saved output.svg");
    }
}
