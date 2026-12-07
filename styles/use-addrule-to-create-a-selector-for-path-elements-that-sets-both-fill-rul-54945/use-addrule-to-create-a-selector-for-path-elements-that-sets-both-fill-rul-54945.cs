// Task: Use AddRule to create a selector for path elements that sets both fill-rule and clip-rule
//       properties, then save.

using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using System.Drawing;

class Program
{
    static void Main()
    {
        // Create a new empty SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Build the root <svg> element, add a <style> block with a CSS rule for <path>,
            // and add a simple <path> element so the document is not empty.
            new SVGSVGElementBuilder()
                .Width(400).Height(300)
                .AddStyle(style => style
                    .Type("text/css")
                    .AddRule("path", "fill-rule: evenodd; clip-rule: evenodd;"))
                .AddPath(p => p
                    .D(d => d
                        .M(50, 50)
                        .L(350, 50)
                        .L(350, 250)
                        .L(50, 250)
                        .Z())
                    .Stroke(Color.Black))
                .Build(document.RootElement);

            // Save the SVG file
            string outputPath = "output.svg";
            document.Save(outputPath);
        }
    }
}
