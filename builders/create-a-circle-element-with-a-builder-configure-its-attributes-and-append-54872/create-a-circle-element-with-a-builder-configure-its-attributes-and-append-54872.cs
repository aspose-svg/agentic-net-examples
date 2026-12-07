// Task: Create a <circle> element with a builder, configure its attributes, and append it to the root <svg>;
//       attach the constructed elements and save a local SVG document.

using System;
using System.Drawing;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new empty SVG document (contains a root <svg> element)
        using (SVGDocument document = new SVGDocument())
        {
            // Build a <circle> element with desired attributes using the fluent builder API
            SVGCircleElement circle = new SVGCircleElementBuilder()
                .Cx(150)                     // center X
                .Cy(100)                     // center Y
                .R(80)                       // radius
                .Fill(Paint.None)            // no fill
                .Stroke(Color.Blue)          // blue stroke
                .StrokeWidth(4)              // stroke thickness
                .Build(document);            // construct the element in the document

            // Append the newly created circle to the root <svg> element
            document.RootElement.AppendChild(circle);

            // Save the SVG to a file in the current working directory
            string outputPath = "output.svg";
            document.Save(outputPath);

            // Inform the user
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
