// Task: Use AddRule to add a rectangle selector defining stroke width and dash array properties, then save.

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
            // Get the root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // Build a <style> element with a CSS rule for <rect>
            SVGStyleElementBuilder styleBuilder = new SVGStyleElementBuilder()
                .AddRule("rect", "stroke-width:2;stroke-dasharray:5,5;");

            // Build the <style> element and attach it to the root <svg>
            var styleElement = styleBuilder.Build(document);
            svgRoot.AppendChild(styleElement);

            // Add a rectangle so the document is not empty
            var rectElement = new SVGRectElementBuilder()
                .X(20).Y(20).Width(200).Height(100)
                .Fill(Paint.None)
                .Stroke(Color.Black)
                .Build(document);
            svgRoot.AppendChild(rectElement);

            // Save the SVG document
            string outputPath = "output.svg";
            document.Save(outputPath);
        }
    }
}
