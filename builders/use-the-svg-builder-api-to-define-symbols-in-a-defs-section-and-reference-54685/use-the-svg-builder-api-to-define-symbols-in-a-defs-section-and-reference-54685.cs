// Task: Use the SVG Builder API to define symbols in a defs section and reference them, then save.

using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using System.Drawing;

class Program
{
    static void Main()
    {
        // Create a new empty SVG document
        using (var document = new SVGDocument())
        {
            // Build the root <svg> element and its children using the Builder API
            new SVGSVGElementBuilder()
                .WithXlink()                     // Enable xlink namespace for <use> hrefs
                .Width(300).Height(200)          // Canvas size
                // Define a <symbol> inside <defs>
                .AddDefs(d => d
                    .AddSymbol(s => s
                        .Id("mySymbol")                         // Symbol identifier
                        .ViewBox(0, 0, 100, 100)    // Define viewBox via generic attribute
                        // Content of the symbol: a red rectangle
                        .AddRect(r => r
                            .Rect(0, 0, 100, 100)
                            .Fill(Color.Red))))
                // Reference the symbol with a <use> element
                .AddUse(u => u
                    .Href("#mySymbol")   // Reference the symbol by its ID
                    .X(50).Y(30))        // Position of the used instance
                // Build the constructed hierarchy into the document's root element
                .Build(document.RootElement);

            // Save the resulting SVG file
            const string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
