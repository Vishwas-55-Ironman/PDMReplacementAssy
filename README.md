# ReplaceAssy

WinForms application for SOLIDWORKS 2023 that replaces a top-level assembly component in the active assembly with another assembly found in a selected SOLIDWORKS PDM vault.

## Project

- Visual Studio solution: `ReplaceAssy.sln`
- Target framework: .NET Framework 4.8
- Platform: x64
- SOLIDWORKS references:
  - `SolidWorks.Interop.sldworks.dll`
  - `SolidWorks.Interop.swconst.dll`
- PDM reference:
  - `EPDM.Interop.epdm.dll`

The current project references the DLLs installed under:

- `C:\Program Files\SOLIDWORKS Corp\SOLIDWORKS (2)\api\redist`
- `C:\Program Files\SOLIDWORKS Corp\SOLIDWORKS PDM (2)`

If your SOLIDWORKS installation folder is different, update the reference paths in `ReplaceAssy\ReplaceAssy.csproj`.

## Use

1. Open SOLIDWORKS 2023.
2. Open the assembly where a component must be replaced.
3. Run this WinForms app.
4. Select the PDM vault.
5. Enter the current assembly number.
6. Enter the replacement assembly number.
7. Click **Search and replace**.
8. Check rebuild status and mates in SOLIDWORKS before saving.

Assembly numbers may be entered with or without `.sldasm`.

## Important

`ReplaceComponents2` works on selected components in the active assembly. This app searches top-level components. If the assembly to replace is nested inside a sub-assembly, open that parent sub-assembly and run the tool there.
