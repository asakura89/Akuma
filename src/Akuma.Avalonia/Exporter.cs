using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using NPOI.HSSF.UserModel;
using NPOI.HSSF.Util;
using NPOI.SS.UserModel;

namespace Akuma
{
    public static class Exporter
    {
        public static String ToExcel(DataTable dt)
        {
            var workbook = new HSSFWorkbook();
            ISheet sheet = workbook.CreateSheet("Akuma");
            IFont font = workbook.CreateFont();
            font.FontHeightInPoints = 10;
            font.Color = HSSFColor.White.Index;
            font.FontName = "Arial";
            font.IsBold = true;

            ICellStyle style = workbook.CreateCellStyle();
            // foreground, not background: a solid fill is drawn with the foreground color
            style.FillForegroundColor = HSSFColor.Grey50Percent.Index;
            style.FillPattern = FillPattern.SolidForeground;
            style.Alignment = HorizontalAlignment.Center;
            style.SetFont(font);

            IRow header = sheet.CreateRow(0);
            for (Int32 col = 0; col < dt.Columns.Count; col++)
            {
                ICell cell = header.CreateCell(col);
                cell.SetCellValue(dt.Columns[col].ColumnName);
                cell.CellStyle = style;
            }

            // the WinForms version starts at dt.Rows[1] and loses the first task
            for (Int32 row = 0; row < dt.Rows.Count; row++)
            {
                IRow line = sheet.CreateRow(row + 1);
                for (Int32 col = 0; col < dt.Columns.Count; col++)
                    line.CreateCell(col).SetCellValue(dt.Rows[row][col].ToString());
            }

            // not AutoSizeColumn: it throws on a machine without fonts, and the export is lost
            for (Int32 col = 0; col < dt.Columns.Count; col++)
            {
                Int32 longest = dt.Rows.Cast<DataRow>().Select(dr => dr[col].ToString().Length).Append(dt.Columns[col].ColumnName.Length).Max();
                sheet.SetColumnWidth(col, Math.Min(longest + 2, 255) * 256);
            }

            String file = GetFilename(".xls");
            using (FileStream stream = File.Create(file))
                workbook.Write(stream);

            return file;
        }

        public static String ToTodotxt(DataTable dt)
        {
            var lines = new StringBuilder();
            foreach (DataRow dr in dt.Rows)
                lines.AppendLine(String.Format("{0} {1} +{2} {3} {4}", Convert.ToDateTime(dr["Start"]).ToString("yyyy-MM-dd"), dr["Title"],
                    dr["ListTitle"], dr["TotalTime"], dr["Timespan"]));

            String file = GetFilename(".txt");
            File.AppendAllText(file, lines.ToString(), Encoding.UTF8);
            return file;
        }

        private static String GetFilename(String extension)
        {
            return "Exported_Akuma_" + DateTime.Now.ToString("yyyyMMddHHmmss") + extension;
        }
    }
}
