// Task: Load a local SVG file, use QuerySelectorAll to increase stroke width of selected <line> elements,
//       and save.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Collections;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // Load the local SVG file (input.svg) from the working directory
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Get the root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // Select all <line> elements using QuerySelectorAll
            NodeList lineNodes = svgRoot.QuerySelectorAll("line");

            // Obtain the view that can compute CSS styles
            var view = (IViewCSS)document.DefaultView;

            // Increase the stroke-width of each line
            foreach (Node node in lineNodes)
            {
                if (node is not SVGLineElement line) continue;

                // Get the computed style for the line element
                ICSSStyleDeclaration computedStyle = view.GetComputedStyle(line, null);
                string widthValue = computedStyle?.GetPropertyValue("stroke-width") ?? line.GetAttribute("stroke-width");

                // Parse the current width; default to 1 if parsing fails
                float width = 1f;
                if (!float.TryParse(widthValue, out width))
                {
                    width = 1f;
                }

                // Increase the width (e.g., by 2 units)
                width += 2f;

                // Apply the new stroke-width as an inline style (overrides stylesheet)
                line.Style.SetProperty("stroke-width", width.ToString(), string.Empty);
            }

            // Save the edited SVG to a new file
            string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine("Saved output.svg");
        }
    }
}
