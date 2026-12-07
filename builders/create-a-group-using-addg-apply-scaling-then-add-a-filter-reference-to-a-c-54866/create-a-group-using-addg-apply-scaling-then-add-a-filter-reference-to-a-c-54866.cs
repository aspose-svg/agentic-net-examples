// Task: Create a group using AddG, apply scaling, then add a filter reference to a child circle; attach the
//       constructed elements and save a local SVG document.

using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        const string outputPath = "output.svg";

        using (SVGDocument document = new SVGDocument())
        {
            new SVGSVGElementBuilder()
                .AddDefs(defs => defs
                    .AddFilter(filter => filter
                        .Id("myFilter")
                        .AddFeGaussianBlur(b => b.StdDeviation(3, 3))))
                .AddG(g => g
                    .Transform(t => t.Scale(2))
                    .AddCircle(c => c
                        .Cx(50)
                        .Cy(50)
                        .R(30)
                        .Filter(f => f.FilterId("myFilter"))))
                .Build(document.RootElement);

            document.Save(outputPath);
        }
    }
}
