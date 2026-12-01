using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Xml;

namespace StudentMaker.Core
{
    /// <summary>
    /// 외부 패키지 없이 .xlsx(OOXML)의 첫 번째 시트를 행·열 문자열 표로 읽는다.
    /// 공유 문자열·인라인 문자열·숫자/불리언 셀의 캐시 값을 지원한다. 수식은 계산하지 않고 저장된 값을 쓴다.
    /// </summary>
    public static class XlsxReader
    {
        const string RelNs = "http://schemas.openxmlformats.org/officeDocument/2006/relationships";

        public static List<List<string>> ReadFirstSheet(string path)
        {
            using (var fs = File.OpenRead(path))
            using (var zip = new ZipArchive(fs, ZipArchiveMode.Read))
            {
                var strings = ReadSharedStrings(zip);
                string sheetPath = FindFirstSheetPath(zip);
                var entry = zip.GetEntry(sheetPath);
                if (entry == null) throw new FormatException("워크시트를 찾을 수 없습니다: " + sheetPath);
                using (var s = entry.Open())
                {
                    var doc = LoadXml(s);
                    return ReadRows(doc, strings);
                }
            }
        }

        static XmlDocument LoadXml(Stream s)
        {
            var settings = new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null };
            var doc = new XmlDocument { XmlResolver = null };
            using (var xr = XmlReader.Create(s, settings)) doc.Load(xr);
            return doc;
        }

        static List<string> ReadSharedStrings(ZipArchive zip)
        {
            var list = new List<string>();
            var entry = zip.GetEntry("xl/sharedStrings.xml");
            if (entry == null) return list;
            using (var s = entry.Open())
            {
                var doc = LoadXml(s);
                foreach (XmlNode si in doc.DocumentElement.ChildNodes)
                {
                    if (si.LocalName != "si") continue;
                    var sb = new System.Text.StringBuilder();
                    foreach (XmlNode part in si.ChildNodes)
                    {
                        if (part.LocalName == "t") sb.Append(part.InnerText);
                        else if (part.LocalName == "r")
                            foreach (XmlNode t in part.ChildNodes) if (t.LocalName == "t") sb.Append(t.InnerText);
                    }
                    list.Add(sb.ToString());
                }
            }
            return list;
        }

        static string FindFirstSheetPath(ZipArchive zip)
        {
            const string fallback = "xl/worksheets/sheet1.xml";
            var wbEntry = zip.GetEntry("xl/workbook.xml");
            var relEntry = zip.GetEntry("xl/_rels/workbook.xml.rels");
            if (wbEntry == null || relEntry == null) return fallback;

            string rId = null;
            using (var s = wbEntry.Open())
            {
                var wb = LoadXml(s);
                var sheet = wb.GetElementsByTagName("sheet").Cast<XmlElement>().FirstOrDefault();
                if (sheet != null) rId = sheet.GetAttribute("id", RelNs);
            }
            if (string.IsNullOrEmpty(rId)) return fallback;

            using (var s = relEntry.Open())
            {
                var rels = LoadXml(s);
                foreach (XmlElement rel in rels.GetElementsByTagName("Relationship"))
                {
                    if (rel.GetAttribute("Id") != rId) continue;
                    string target = rel.GetAttribute("Target");
                    if (target.StartsWith("/")) return target.TrimStart('/');
                    return "xl/" + target;
                }
            }
            return fallback;
        }

        static List<List<string>> ReadRows(XmlDocument doc, List<string> strings)
        {
            var table = new List<List<string>>();
            foreach (XmlNode sheetData in doc.DocumentElement.ChildNodes)
            {
                if (sheetData.LocalName != "sheetData") continue;
                foreach (XmlNode rowNode in sheetData.ChildNodes)
                {
                    if (rowNode.LocalName != "row") continue;
                    var row = new List<string>();
                    foreach (XmlNode cell in rowNode.ChildNodes)
                    {
                        if (cell.LocalName != "c") continue;
                        int col = ColumnIndex(((XmlElement)cell).GetAttribute("r"));
                        while (row.Count <= col) row.Add("");
                        row[col] = CellText((XmlElement)cell, strings);
                    }
                    table.Add(row);
                }
            }
            return table;
        }

        /// <summary>"B2" → 1 (0부터). 열 문자가 없으면 0.</summary>
        public static int ColumnIndex(string cellRef)
        {
            int n = 0, i = 0;
            for (; i < cellRef.Length && char.IsLetter(cellRef[i]); i++)
                n = n * 26 + (char.ToUpperInvariant(cellRef[i]) - 'A' + 1);
            return n > 0 ? n - 1 : 0;
        }

        static string CellText(XmlElement cell, List<string> strings)
        {
            string type = cell.GetAttribute("t");
            if (type == "inlineStr")
            {
                var sb = new System.Text.StringBuilder();
                foreach (XmlNode n in cell.ChildNodes)
                {
                    if (n.LocalName != "is") continue;
                    foreach (XmlNode t in n.ChildNodes)
                    {
                        if (t.LocalName == "t") sb.Append(t.InnerText);
                        else if (t.LocalName == "r") foreach (XmlNode rt in t.ChildNodes) if (rt.LocalName == "t") sb.Append(rt.InnerText);
                    }
                }
                return sb.ToString();
            }

            string v = null;
            foreach (XmlNode n in cell.ChildNodes) if (n.LocalName == "v") { v = n.InnerText; break; }
            if (v == null) return "";
            if (type == "s")
            {
                if (int.TryParse(v, out int idx) && idx >= 0 && idx < strings.Count) return strings[idx];
                throw new FormatException("공유 문자열 인덱스가 잘못되었습니다: " + v);
            }
            if (type == "b") return v == "1" ? "TRUE" : "FALSE";
            return v;   // 숫자(n)·문자열(str)·오류(e) 등은 저장된 값을 그대로 사용
        }
    }
}
