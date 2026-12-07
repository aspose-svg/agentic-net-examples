// Task: Create a styled circle using RuleBuilder, assigning fill and stroke from defined CSS rules, then
//       save.

using System;
using System.Drawing;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new empty SVG document.
        using (SVGDocument document = new SVGDocument())
        {
            // Root <svg> element.
            SVGSVGElement svgRoot = document.RootElement;

            // ---------- Define CSS rules with RuleBuilder ----------
            // Build a rule that sets fill and stroke using fluent methods.
            RuleBuilder ruleBuilder = new RuleBuilder();
            ruleBuilder.Fill(Color.Red);
            ruleBuilder.Stroke(Color.Blue);
            string ruleBody = ruleBuilder.Build(); // e.g., "fill:#FF0000;stroke:#0000FF;"

            // Complete CSS rule for the class selector ".myCircle".
            string css = $".myCircle {{{ruleBody}}}";

            // Create a <style> element using the builder API.
            var styleBuilder = new SVGStyleElementBuilder();
            SVGStyleElement styleElement = styleBuilder.Build(document);
            styleElement.TextContent = css;
            svgRoot.AppendChild(styleElement);

            // ---------- Create a circle that uses the CSS class ----------
            SVGCircleElement circle = new SVGCircleElementBuilder()
                .Cx(150)
                .Cy(100)
                .R(50)
                .Class("myCircle")
                .Build(document);

            // Add the circle to the SVG root.
            svgRoot.AppendChild(circle);

            // Save the SVG file.
            const string outputFile = "styled-circle.svg";
            document.Save(outputFile);
            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
