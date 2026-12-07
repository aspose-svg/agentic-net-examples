# Output Files Not Included

The example [`create-a-configuration-call-iuseragentservice-fontssettings-setfontslookup-55550.cs`](../create-a-configuration-call-iuseragentservice-fontssettings-setfontslookup-55550.cs) produced this file, but it is not in this repository:

| File | Why it is not included |
|------|------------------------|
| `handwrittenFonts/AGENCYB.TTF` | a font file; fonts copied from Windows may not be redistributed |

The code itself is complete. Run the example and it creates the missing file with the fonts on your computer (on Windows, from the Windows Fonts folder; on Linux or macOS, change the font path in the code to a font you have).

Task: Create a Configuration, call IUserAgentService.FontsSettings.SetFontsLookupFolder for handwrittenFonts before loading local signature.svg, then render to PNG with ImageSaveOptions and save the file.
