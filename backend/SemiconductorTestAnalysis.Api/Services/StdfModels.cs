namespace SemiconductorTestAnalysis.Api.Services;

/// <summary>
/// 從 STDF 解析出的頂層資料（MIR/Lot/Part 等）。
/// </summary>
public class StdfData
{
    public string? LotId { get; set; }
    public string? PartNumber { get; set; }
    public DateTime? TestDate { get; set; }
    public IReadOnlyList<StdfWaferData> Wafers { get; set; } = Array.Empty<StdfWaferData>();
}

/// <summary>
/// 單一 Wafer 的 WIR/WRR 與其下 TestSuites、Dies。
/// </summary>
public class StdfWaferData
{
    public string? WaferId { get; set; }
    public int WaferIndex { get; set; }
    public IReadOnlyList<StdfDieData> Dies { get; set; } = Array.Empty<StdfDieData>();
    public IReadOnlyList<StdfTestSuiteData> TestSuites { get; set; } = Array.Empty<StdfTestSuiteData>();
}

/// <summary>
/// 單一 TestSuite（對應 STDF 內一組 PIR/PTR/PRR 或 FTR）。
/// </summary>
public class StdfTestSuiteData
{
    public string? Name { get; set; }
    public int Sequence { get; set; }
    public DateTime? StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public IReadOnlyList<StdfTestItemDef> TestItems { get; set; } = Array.Empty<StdfTestItemDef>();
    public IReadOnlyList<StdfResultRecord> Results { get; set; } = Array.Empty<StdfResultRecord>();
}

/// <summary>
/// 測試項目定義（STDF PTR/FTR 的 TEST_NUM + TEST_TXT 等）。
/// </summary>
public class StdfTestItemDef
{
    public int TestNumber { get; set; }
    public string? Name { get; set; }
    public string? Units { get; set; }
    public double? LowLimit { get; set; }
    public double? HighLimit { get; set; }
}

/// <summary>
/// 單一 Die（STDF PRR 的 X_COORD, Y_COORD, HARD_BIN, SOFT_BIN, PASS_FAIL）。
/// </summary>
public class StdfDieData
{
    public int X { get; set; }
    public int Y { get; set; }
    public bool Pass { get; set; }
    public byte? HardBin { get; set; }
    public byte? SoftBin { get; set; }
}

/// <summary>
/// 單筆 PTR/FTR 結果：DieIndex + TestNumber + 量測值。
/// </summary>
public class StdfResultRecord
{
    public int DieIndex { get; set; }
    public int TestNumber { get; set; }
    public string? TestName { get; set; }
    public double? ResultValue { get; set; }
    public string? ResultText { get; set; }
    public byte? PassFail { get; set; }
}
