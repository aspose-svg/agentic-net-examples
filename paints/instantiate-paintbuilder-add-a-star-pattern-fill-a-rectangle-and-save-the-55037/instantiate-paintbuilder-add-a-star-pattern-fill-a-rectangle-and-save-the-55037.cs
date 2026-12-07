// Task: Instantiate PaintBuilder, add a star pattern, fill a rectangle, and save the SVG file.

using System;
using System.Drawing;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Prepare a PaintBuilder that references the pattern with id "stars"
            PaintBuilder paintBuilder = new PaintBuilder().PaintServerId("stars");

            // Build the <svg> root element with a pattern and a rectangle that uses the pattern as fill
            SVGSVGElement svg = new SVGSVGElementBuilder()
                .Width(100, LengthType.Percentage)
                .Height(100, LengthType.Percentage)
                .ViewBox(0, 0, 400, 400)
                .AddG(g => g
                    // Define a star pattern with id "stars"
                    .AddPattern(p => p
                        .Id("stars")
                        .ViewBox(0, 0, 20, 20)
                        .Width(5, LengthType.Percentage)
                        .Height(5, LengthType.Percentage)
                        .PatternUnits(CoordinateUnits.UserSpaceOnUse)
                        .AddPolygon(
                            points: new double[] { 5, 0, 7, 3, 10, 5, 7, 7, 5, 10, 3, 7, 0, 5, 3, 3 },
                            fill: Color.Teal)
                        .AddPolygon(
                            points: new double[] { 15, 0, 17, 3, 20, 5, 17, 7, 15, 10, 13, 7, 10, 5, 13, 3 },
                            fill: Color.DarkRed)
                        .AddPolygon(
                            points: new double[] { 15, 10, 17, 13, 20, 15, 17, 17, 15, 20, 13, 17, 10, 15, 13, 13 },
                            fill: Color.DarkBlue))
                    // Add a rectangle and fill it with the previously defined pattern using the prepared PaintBuilder
                    .AddRect(r => r
                        .Rect(20, 40, 440, 80)
                        .Fill(p =>
                        {
                            // Use the previously created PaintBuilder to set the fill
                            p.PaintServerId(paintBuilder.Build());
                        })))
                .Build(document.FirstChild as SVGSVGElement);

            // Save the SVG file
            const string outputFile = "pattern-stars.svg";
            document.Save(outputFile);
            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
