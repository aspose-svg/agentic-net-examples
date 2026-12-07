// Task: Load an SVG file, apply consistent styling using presentation attributes, and save the SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        const string inputFile = "input.svg";
        const string outputFile = "styled.svg";

        using (SVGDocument document = new SVGDocument(inputFile))
        {
            // Apply presentation attributes to all graphic shape elements.
            var shapes = document.QuerySelectorAll("rect, circle, ellipse, line, polyline, polygon, path");
            foreach (Element shape in shapes)
            {
                shape.SetAttribute("stroke", "#222222");
                shape.SetAttribute("stroke-width", "2");
                shape.SetAttribute("fill", "none");
            }

            // The element <rect id="swatchStyled"> has an inline style that overrides
            // presentation attributes. Remove the inline style and re‑apply the desired attributes.
            Element swatchStyled = document.QuerySelector("#swatchStyled");
            if (swatchStyled != null)
            {
                if (swatchStyled.HasAttribute("style"))
                    swatchStyled.RemoveAttribute("style");

                swatchStyled.SetAttribute("stroke", "#222222");
                swatchStyled.SetAttribute("stroke-width", "2");
                swatchStyled.SetAttribute("fill", "none");
            }

            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
