// Task: Build a filter definition containing Gaussian blur, append the returned filter to defs, reference it
//       from a circle, and save SVG.

using System.Drawing;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create an empty SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Configure the root <svg> element
            new SVGSVGElementBuilder()
                .Width(400)
                .Height(300)
                .Build(document.RootElement);

            // Create a <defs> element and attach it to the root
            var defs = new SVGDefsElementBuilder()
                .Build(document);
            document.RootElement.AppendChild(defs);

            // Create a <filter> element with a Gaussian blur primitive and attach it to <defs>
            var filter = new SVGFilterElementBuilder()
                .Id("blurFilter")
                .AddFeGaussianBlur(g => g.StdDeviation(5, 5))
                .Build(document);
            defs.AppendChild(filter);

            // Create a <circle> that references the filter and attach it to the root
            var circle = new SVGCircleElementBuilder()
                .Cx(150)
                .Cy(150)
                .R(80)
                .Fill(Color.CornflowerBlue)
                .Filter(f => f.FilterId("blurFilter"))
                .Build(document);
            document.RootElement.AppendChild(circle);

            // Save the SVG file
            document.Save("output.svg");
        }
    }
}
