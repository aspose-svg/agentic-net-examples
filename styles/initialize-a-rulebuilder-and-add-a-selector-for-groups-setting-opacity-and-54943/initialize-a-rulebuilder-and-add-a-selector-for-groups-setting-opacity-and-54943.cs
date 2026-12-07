// Task: Initialize a RuleBuilder and add a selector for groups setting opacity and visibility, then save
//       SVG.

using System;
using System.Drawing;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new empty SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Build the root <svg> element and add a <style> block with a rule for groups
            var svgBuilder = new SVGSVGElementBuilder()
                .AddStyle(st => st
                    .Type("text/css")
                    .AddRule("g", r =>
                    {
                        r.Opacity(0.5);
                        r.Visibility(Visibility.Visible);
                    }));

            // Build (or replace) the root <svg> element in the document
            svgBuilder.Build(document.FirstChild as SVGSVGElement);

            // Create a sample group to demonstrate the style rule
            var groupBuilder = new SVGGElementBuilder()
                .Id("sampleGroup")
                .AddRect(r => r
                    .Rect(20, 20, 160, 120)   // x, y, width, height
                    .Fill(Color.Red));        // Fill color for visibility

            // Build the group element and attach it to the SVG root
            var groupElement = groupBuilder.Build(document);
            document.RootElement.AppendChild(groupElement);

            // Save the resulting SVG file
            const string outputPath = "output.svg";
            document.Save(outputPath);

            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
