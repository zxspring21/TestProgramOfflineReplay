namespace SemiconductorTestAnalysis.Api.Services;

/// <summary>
/// STDF 解析 stub：若檔案為空或無法辨識，回傳一筆範例資料供整合測試。
/// 正式環境請替換為實際 STDF 解析（讀取 MIR/SDR/PIR/PTR/FTR/PRR/WIR/WRR 等 record type）。
/// </summary>
public class StdfRecordReaderStub : IStdfRecordReader
{
    public Task<StdfData?> ReadAsync(Stream stream, IList<string> errors, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        // 若 stream 有內容可在此讀取 STDF record type + length + payload，目前回傳範例
        var hasContent = false;
        try
        {
            if (stream.CanSeek && stream.Length > 0) hasContent = true;
        }
        catch
        {
            hasContent = true; // 無法取得 Length 時假設有內容
        }
        if (hasContent)
        {
            // TODO: 實際解析 STDF 二進位格式
            // STDF: 2 bytes record type (e.g. 1,2 = MIR), 1 byte length, N bytes payload
            errors.Add("STDF binary parsing not implemented; using stub data. Replace with real STDF library.");
        }

        var data = new StdfData
        {
            LotId = "LOT-STUB-001",
            PartNumber = "PART-STUB",
            TestDate = DateTime.UtcNow.Date,
            Wafers = new List<StdfWaferData>
            {
                new()
                {
                    WaferId = "W1",
                    WaferIndex = 1,
                    Dies = Enumerable.Range(0, 5).Select(i => new StdfDieData
                    {
                        X = i % 3,
                        Y = i / 3,
                        Pass = i % 2 == 0,
                        HardBin = (byte)(i % 2 + 1),
                        SoftBin = (byte)(i % 3 + 1)
                    }).ToList(),
                    TestSuites = new List<StdfTestSuiteData>
                    {
                        new()
                        {
                            Name = "CP1",
                            Sequence = 1,
                            StartTime = DateTime.UtcNow.AddHours(-1),
                            EndTime = DateTime.UtcNow,
                            TestItems = new List<StdfTestItemDef>
                            {
                                new() { TestNumber = 1, Name = "VDD_min", Units = "V", LowLimit = 0.9, HighLimit = 1.1 },
                                new() { TestNumber = 2, Name = "IDDQ", Units = "uA", LowLimit = 0, HighLimit = 100 }
                            },
                            Results = new List<StdfResultRecord>()
                        }
                    }
                }
            }
        };

        var wafer = data.Wafers[0];
        var suite = wafer.TestSuites[0];
        var dies = wafer.Dies;
        var items = suite.TestItems;
        var results = new List<StdfResultRecord>();
        for (var di = 0; di < dies.Count; di++)
        {
            foreach (var item in items)
            {
                results.Add(new StdfResultRecord
                {
                    DieIndex = di,
                    TestNumber = item.TestNumber,
                    TestName = item.Name,
                    ResultValue = item.TestNumber == 1 ? 1.0 + (di * 0.01) : 50 + di,
                    PassFail = (byte)(di % 2 == 0 ? 1 : 2)
                });
            }
        }
        ((List<StdfResultRecord>)suite.Results).AddRange(results);

        return Task.FromResult<StdfData?>(data);
    }
}
