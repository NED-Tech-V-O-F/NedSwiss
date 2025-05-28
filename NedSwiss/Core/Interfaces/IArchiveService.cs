using NedSwiss.Core.Enums;

namespace NedSwiss.Core.Interfaces
{
    public interface IArchiveService
    {
        Task<byte[]> GenerateExcelExportAsync(ExportDataType dataType, DateTime startDate, DateTime endDate);
    }
}
