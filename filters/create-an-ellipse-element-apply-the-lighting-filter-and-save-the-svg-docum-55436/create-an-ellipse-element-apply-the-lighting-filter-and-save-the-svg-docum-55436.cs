// Task: Create an ellipse element, apply the lighting filter, and save the SVG document; ensure a complete
//       filter in defs is referenced by a visible shape or a locally sourced image, then save the SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // SVG namespace URI used for element creation
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Create a new empty SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Get the root <svg> element
            SVGSVGElement svgRoot = document.RootElement;
            svgRoot.SetAttribute("width", "300");
            svgRoot.SetAttribute("height", "200");

            // ------------------------------------------------------------
            // Create <defs> and a lighting filter inside it
            // ------------------------------------------------------------
            var defs = (Element)document.CreateElementNS(SvgNamespace, "defs");
            svgRoot.AppendChild(defs);

            // <filter id="lighting">
            var filter = (SVGFilterElement)document.CreateElementNS(SvgNamespace, "filter");
            filter.Id = "lighting";
            // Optional filter region attributes
            filter.SetAttribute("x", "0");
            filter.SetAttribute("y", "0");
            filter.SetAttribute("width", "200%");
            filter.SetAttribute("height", "200%");
            defs.AppendChild(filter);

            // <feSpecularLighting result="light" specularExponent="30" lighting-color="#ddd">
            var feSpecular = (Element)document.CreateElementNS(SvgNamespace, "feSpecularLighting");
            feSpecular.SetAttribute("result", "light");
            feSpecular.SetAttribute("specularExponent", "30");
            feSpecular.SetAttribute("lighting-color", "#ddd");
            filter.AppendChild(feSpecular);

            // <fePointLight x="70" y="70" z="150"/>
            var fePoint = (Element)document.CreateElementNS(SvgNamespace, "fePointLight");
            fePoint.SetAttribute("x", "70");
            fePoint.SetAttribute("y", "70");
            fePoint.SetAttribute("z", "150");
            feSpecular.AppendChild(fePoint);

            // <feComposite in="SourceGraphic" in2="light" operator="arithmetic"
            //               k1="0" k2="1" k3="1" k4="0"/>
            var feComposite = (Element)document.CreateElementNS(SvgNamespace, "feComposite");
            feComposite.SetAttribute("in", "SourceGraphic");
            feComposite.SetAttribute("in2", "light");
            feComposite.SetAttribute("operator", "arithmetic");
            feComposite.SetAttribute("k1", "0");
            feComposite.SetAttribute("k2", "1");
            feComposite.SetAttribute("k3", "1");
            feComposite.SetAttribute("k4", "0");
            filter.AppendChild(feComposite);

            // ------------------------------------------------------------
            // Create an ellipse and apply the lighting filter
            // ------------------------------------------------------------
            SVGEllipseElement ellipse = new SVGEllipseElementBuilder()
                .Cx(150)          // center X
                .Cy(100)          // center Y
                .Rx(80)           // radius X
                .Ry(50)           // radius Y
                .Build(document); // build the element in the document

            // Visual styling
            ellipse.SetAttribute("fill", "orange");
            // Reference the filter defined above
            ellipse.SetAttribute("filter", "url(#lighting)");

            // Add the ellipse to the SVG root
            svgRoot.AppendChild(ellipse);

            // ------------------------------------------------------------
            // Save the SVG document
            // ------------------------------------------------------------
            const string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
