// Task: Instantiate SVGSVGElementBuilder, add a defs block with two filters, and save the SVG; use element-
//       builder Build(document), attach returned children to the SVG root, and save the document.

using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        using (var document = new SVGDocument())
        {
            // Build the root <svg> element.
            SVGSVGElement svg = new SVGSVGElementBuilder()
                .Width(200).Height(200)
                .Build(document.RootElement);

            // Build a <defs> element containing two filters.
            var defs = new SVGDefsElementBuilder()
                .AddFilter(f => f
                    .Id("filter1")
                    .AddFeGaussianBlur(g => g.StdDeviation(3, 3)))
                .AddFilter(f => f
                    .Id("filter2")
                    .AddFeOffset(o => o.Dx(5).Dy(5)))
                .Build(document);

            // Attach the <defs> element to the root <svg>.
            svg.AppendChild(defs);

            // Save the SVG document.
            document.Save("output.svg");
        }
    }
}
