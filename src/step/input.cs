// SPDX-License-Identifier: LGPL-3.0-or-later
//
// This file is part of Fahrenheit, © 2023-2026 The Fahrenheit contributors.
// It is licensed to you under the GNU Lesser General Public License, version 3.0 or later. See COPYING, COPYING.LESSER.

namespace Fahrenheit.Tools.STEP;

/// <summary>
///     Represents a function identical in both games.
/// </summary>
internal struct FhCommonFuncDecl {
    [CsvColumn("Source Namespace")]
    public string SourceNamespace      { get; set; }
    [CsvColumn("Source Label")]
    public string SourceLabel          { get; set; }
    [CsvColumn("Dest Namespace")]
    public string DestNamespace        { get; set; }
    [CsvColumn("Dest Label")]
    public string DestLabel            { get; set; }

    [CsvColumn("Source Address")]
    [CsvConverter(typeof(AddressConverter))]
    public int    SourceAddress        { get; set; }
    [CsvColumn("Dest Address")]
    [CsvConverter(typeof(AddressConverter))]
    public int    DestAddress          { get; set; }

    [CsvColumn("Multiple Source Labels?")]
    [CsvDefault(0)]
    public int    SourceLabelCount     { get; set; }
    [CsvColumn("Multiple Dest Labels?")]
    [CsvDefault(0)]
    public int    DestLabelCount       { get; set; }
}

/// <summary>
///     Represents a function declaration exported from Ghidra.
/// </summary>
internal struct FhFuncDecl {
    public string Name      { get; set; }
    [CsvConverter(typeof(AddressConverter))]
    public int    Location  { get; set; }
    [CsvColumn("Function Signature")]
    public string Signature { get; set; }
    [CsvColumn("Symbol Source")]
    public string Source    { get; set; }
    [CsvColumn("Symbol Type")]
    public string Type      { get; set; }
    [CsvColumn("Function Name")]
    public string FuncName  { get; set; }
    [CsvColumn("Function Calling Convention")]
    public string CallConv  { get; set; }
    public string Namespace { get; set; }
}

/// <summary>
///     Represents a global/data symbol exported from Ghidra.
/// </summary>
internal struct FhDataLabelDecl {
    public string Name      { get; set; }
    [CsvConverter(typeof(AddressConverter))]
    public int    Location  { get; set; }
    public string Type      { get; set; }
    [CsvColumn("Data Type")]
    public string DataType  { get; set; }
    public string Namespace { get; set; }
    public string Source    { get; set; }
}

/* [fkelava 29/07/26 20:53]
 * Ghidra exports source and destination addresses as ex. '00400F90'.
 * Thus we need to convert from hex and subtract the image base to obtain what we actually need, the offset from imagebase.
 */

public class AddressConverter : ICsvConverter<int> {
    public int Read(CsvReader reader, int index) {
        return int.Parse(reader.GetString(index), NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture) - 0x400_000;
    }

    public void Write(CsvWriter writer, int value) {
        throw new NotImplementedException();
    }
}
