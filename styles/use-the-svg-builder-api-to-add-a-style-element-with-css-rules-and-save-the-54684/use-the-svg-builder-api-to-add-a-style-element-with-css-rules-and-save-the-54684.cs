// Task: Use the SVG Builder API to add a style element with CSS rules and save the styled SVG.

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
            // Build the root <svg> element with size and a <style> element.
            var svgBuilder = new SVGSVGElementBuilder()
                .Width(400).Height(300)
                .AddStyle(st => st
                    .Type("text/css")
                    .AddRule(".shape", r =>
                    {
                        r.Fill(Color.FromArgb(255, 0, 0));
                        r.Stroke(Color.FromArgb(0, 0, 0));
                        r.StrokeWidth(2);
                    }));

            // Finalize the root element.
            SVGSVGElement svgRoot = svgBuilder.Build(document.FirstChild as SVGSVGElement);

            // Create a rectangle that will be styled by the CSS rule.
            var rect = new SVGRectElementBuilder()
                .X(50).Y(50).Width(200).Height(100)
                .Build(document);

            // Assign the CSS class to the rectangle.
            rect.SetAttribute("class", "shape");

            // Append the rectangle to the SVG root.
            svgRoot.AppendChild(rect);

            // Save the styled SVG.
            document.Save("styled.svg");
        }
    }
}
