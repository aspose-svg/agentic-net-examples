// Task: Define a mask with ID "maskD" using AddDefs and apply it to a group element; attach the constructed
//       elements and save a local SVG document.

using System;
using System.Drawing;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new empty SVG document
        using (var document = new SVGDocument())
        {
            // Build the root <svg> element, define a mask and a group that uses the mask
            var svg = new SVGSVGElementBuilder()
                .Width(200).Height(200)                     // Canvas size
                .AddDefs(def => def
                    // Define a mask with ID "maskD"
                    .AddMask(m => m
                        .Id("maskD")
                        .MaskUnits(CoordinateUnits.ObjectBoundingBox)
                        .MaskContentUnits(CoordinateUnits.ObjectBoundingBox)
                        // Left half visible (white), right half hidden (black)
                        .AddRect(r => r
                            .Rect(0, 0, 0.5, 1)            // Left half
                            .Fill(Color.White))
                        .AddRect(r => r
                            .Rect(0.5, 0, 0.5, 1)          // Right half
                            .Fill(Color.Black))))
                // Create a group that references the mask
                .AddG(g => g
                    .Id("maskedGroup")
                    .Mask(p => p.MaskSourceId("maskD"))
                    // Content inside the masked group – a blue rectangle covering the canvas
                    .AddRect(r => r
                        .Rect(0, 0, 200, 200)
                        .Fill(Color.Blue)))
                // Build the constructed elements into the document's root <svg>
                .Build(document.RootElement);

            // Save the SVG file
            document.Save("output.svg");
            Console.WriteLine("Saved output.svg");
        }
    }
}
