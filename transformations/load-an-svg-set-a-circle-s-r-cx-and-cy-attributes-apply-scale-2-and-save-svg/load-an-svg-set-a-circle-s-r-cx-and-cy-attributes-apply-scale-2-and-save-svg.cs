// Task: Load an SVG, set a circle's r, cx and cy attributes, apply scale(2), and save SVG.

using System;
using System.Linq;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // Load the existing SVG file (input.svg is present in the working directory)
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Find the first <circle> element in the document
            SVGCircleElement circle = document.GetElementsByTagName("circle")
                                              .First() as SVGCircleElement;

            // Change geometry values – use values different from the current ones
            // Choose coordinates that keep the scaled circle inside the 400x300 canvas
            float newCx = 50f;
            float newCy = 50f;
            float newR  = circle.R.BaseVal.Value + 5f; // increase radius

            circle.Cx.BaseVal.Value = newCx;
            circle.Cy.BaseVal.Value = newCy;
            circle.R.BaseVal.Value  = newR;

            // Apply a uniform scale of 2 (about the origin). The chosen centre ensures visibility.
            circle.SetAttribute("transform", "scale(2)");

            // Save the modified SVG
            document.Save("output.svg");
        }

        Console.WriteLine("Saved output.svg");
    }
}
