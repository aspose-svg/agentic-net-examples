// Task: Create a text element, set font attributes, apply a colored drop shadow filter, and save; ensure a
//       complete filter in defs is referenced by a visible shape or a locally sourced image, then save the
//       SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Filters;
using Aspose.Svg.DataTypes;

class Program
{
    static void Main()
    {
        // SVG namespace URI
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Create a new empty SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // ------------------------------------------------------------
            // 1. Define a drop‑shadow filter inside <defs>
            // ------------------------------------------------------------
            SVGDefsElement defs = (SVGDefsElement)document.CreateElementNS(SvgNamespace, "defs");
            svgRoot.AppendChild(defs);

            SVGFilterElement filter = (SVGFilterElement)document.CreateElementNS(SvgNamespace, "filter");
            filter.Id = "text-shadow";
            filter.SetAttribute("x", "-20px");
            filter.SetAttribute("y", "-20px");
            filter.SetAttribute("width", "150px");
            filter.SetAttribute("height", "150px");
            defs.AppendChild(filter);

            SVGFEDropShadowElement feDropShadow = (SVGFEDropShadowElement)document.CreateElementNS(SvgNamespace, "feDropShadow");
            // Set blur radius
            feDropShadow.StdDeviationX.BaseVal = 3;
            feDropShadow.StdDeviationY.BaseVal = 3;
            // Set offset and colour
            feDropShadow.SetAttribute("dx", "3");
            feDropShadow.SetAttribute("dy", "3");
            feDropShadow.SetAttribute("flood-color", "LightCoral");
            filter.AppendChild(feDropShadow);

            // ------------------------------------------------------------
            // 2. Add a local raster image (optional, just to show a visible shape)
            // ------------------------------------------------------------
            SVGImageElement image = (SVGImageElement)document.CreateElementNS(SvgNamespace, "image");
            image.Href.BaseVal = "image.png"; // local file present in the sandbox
            // Set size (96x64) – convert to pixels
            image.Width.BaseVal.ConvertToSpecifiedUnits(SVGLength.SVG_LENGTHTYPE_PX);
            image.Height.BaseVal.ConvertToSpecifiedUnits(SVGLength.SVG_LENGTHTYPE_PX);
            image.Width.BaseVal.Value = 96;
            image.Height.BaseVal.Value = 64;
            image.X.BaseVal.Value = 20;
            image.Y.BaseVal.Value = 20;
            svgRoot.AppendChild(image);

            // ------------------------------------------------------------
            // 3. Create a <text> element, set font attributes and apply the filter
            // ------------------------------------------------------------
            SVGTextElement text = (SVGTextElement)document.CreateElementNS(SvgNamespace, "text");
            text.Style.FontSize = "4em";               // font size
            text.SetAttribute("x", "20px");            // horizontal position
            text.SetAttribute("y", "120px");           // vertical position
            text.SetAttribute("fill", "CornflowerBlue"); // text colour
            text.SetAttribute("filter", "url(#text-shadow)"); // reference the filter
            text.TextContent = "Drop Shadow Effect";
            svgRoot.AppendChild(text);

            // ------------------------------------------------------------
            // 4. Save the SVG document
            // ------------------------------------------------------------
            const string outputFile = "output.svg";
            document.Save(outputFile);
            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
