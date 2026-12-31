using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Security;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Volo.Abp.Content;

namespace testtttt88.DonHangs;

public partial class DonHangAppService
{
    [Authorize]
    public async Task<IRemoteStreamContent> GetExcelBangKeAsync(string phien)
    {
        var rows = await GetBangKeAsync(phien);
        var file = new MemoryStream();
        using (var zip = new ZipArchive(file, ZipArchiveMode.Create, true))
        {
            void Add(string name, string xml)
            {
                using var writer = new StreamWriter(zip.CreateEntry(name).Open(), new UTF8Encoding(false));
                writer.Write(xml);
            }
            Add("[Content_Types].xml", """
                <Types xmlns="http://schemas.openxmlformats.org/package/2006/content-types">
                  <Default Extension="rels" ContentType="application/vnd.openxmlformats-package.relationships+xml"/>
                  <Default Extension="xml" ContentType="application/xml"/>
                  <Override PartName="/xl/workbook.xml" ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml"/>
                  <Override PartName="/xl/worksheets/sheet1.xml" ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml"/>
                </Types>
                """);
            Add("_rels/.rels", """
                <Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships">
                  <Relationship Id="rId1" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument" Target="xl/workbook.xml"/>
                </Relationships>
                """);
            Add("xl/workbook.xml", """
                <workbook xmlns="http://schemas.openxmlformats.org/spreadsheetml/2006/main" xmlns:r="http://schemas.openxmlformats.org/officeDocument/2006/relationships">
                  <sheets><sheet name="Đối soát" sheetId="1" r:id="rId1"/></sheets>
                </workbook>
                """);
            Add("xl/_rels/workbook.xml.rels", """
                <Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships">
                  <Relationship Id="rId1" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet" Target="worksheets/sheet1.xml"/>
                </Relationships>
                """);
            var sheet = new StringBuilder("""
                <worksheet xmlns="http://schemas.openxmlformats.org/spreadsheetml/2006/main">
                <cols><col min="1" max="8" width="24" customWidth="1"/></cols><sheetData><row>
                """);
            void Text(string value) => sheet.Append($"<c t='inlineStr'><is><t>{SecurityElement.Escape(value)}</t></is></c>");
            foreach (var header in new[] { "Đơn", "Khách trả", "Shop nhận", "Hoa hồng", "Sàn tài trợ", "Cước gốc", "KDExpress tài trợ", "Cước ròng" })
                Text(header);
            sheet.Append("</row>");
            foreach (var row in rows)
            {
                sheet.Append("<row>");
                Text(row.MaDon);
                foreach (var amount in new[] { row.TongTien, row.ThucNhanCuaShop, row.TienHoaHongSan,
                    row.TaiTroSan, row.PhiVanChuyen, row.TaiTroExpress, row.PhiVanChuyen - row.TaiTroExpress })
                    sheet.Append($"<c><v>{amount.ToString(CultureInfo.InvariantCulture)}</v></c>");
                sheet.Append("</row>");
            }
            Add("xl/worksheets/sheet1.xml", sheet.Append("</sheetData></worksheet>").ToString());
        }
        file.Position = 0;
        return new RemoteStreamContent(file, phien + ".xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
    }
}
