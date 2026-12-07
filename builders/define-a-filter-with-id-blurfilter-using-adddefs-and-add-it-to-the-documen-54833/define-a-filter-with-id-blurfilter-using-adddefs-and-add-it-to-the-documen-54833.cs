// Task: Define a filter with ID "blurFilter" using AddDefs and add it to the document; attach the
//       constructed elements and save a local SVG document.

using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new empty SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Build the root <svg> element, add a <defs> section with a filter named "blurFilter"
            // The filter contains a simple Gaussian blur primitive for demonstration
            var svg = new SVGSVGElementBuilder()
                .Width(200).Height(200)
                .AddDefs(def => def
                    .AddFilter(f => f
                        .Id("blurFilter")
                        .AddFeGaussianBlur(gb => gb.StdDeviation(4))
                    )
                )
                // Build the SVG element into the document's root
                .Build(document.FirstChild as SVGSVGElement);

            // Save the resulting SVG to a file in the working directory
            const string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
