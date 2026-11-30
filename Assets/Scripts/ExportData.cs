using System.Collections.Generic;

public struct ExportData
{
    // Split into major version, minor version, and patch version with . as delimiter
    // Example 1.2.1
    public string version;
    public int BPM;
    // split into top and bottom number with / as delimiter
    // Example 2/4
    public string timeSignature;
    public List<string> noteTypes;
    public List<NoteData> notePositions;
}