// Task: Initialize a RuleBuilder and create a CSS selector that sets circle fill color to blue, then save
//       SVG.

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
            // Build the root <svg> element:
            // - set size,
            // - add a <style> block with a rule that makes all <circle> elements blue,
            // - add a sample circle that will be styled by the rule.
            new SVGSVGElementBuilder()
                .Width(200).Height(200)
                .AddStyle(style => style
                    .AddRule("circle", rule => rule.Fill(Color.Blue)))
                .AddCircle(circle => circle
                    .Cx(100).Cy(100).R(50))
                .Build(document.RootElement);

            // Save the SVG file
            const string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
