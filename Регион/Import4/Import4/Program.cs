using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aspose.Cells;

namespace Import4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Workbook wb = new Workbook("Орг.структура.xlsx");

            Worksheet wrk1 = wb.Worksheets[0];
            Worksheet wrk2 = wb.Worksheets[1];

            Cell cell = wrk1.Cells[0,0];

            int rows = wrk1.Cells.MaxDataRow;
            int cols = wrk1.Cells.MaxDataColumn;

            string stri = "";
            int divid = 0;

            int a = 0;
            int b = 0;
            int c = 0;
            int e = 0;

            for (int i = 7; i < rows; i++)
            {
                if (wrk1.Cells[i, 0].Value != null)
                    stri = wrk1.Cells[i, 0].Value.ToString();

                if (stri[2] == ' ' || stri[3] == ' ')
                {
                    string divname = stri.Substring(stri.LastIndexOf('.') + 2);
                    cell = wrk2.Cells[a, 0];
                    cell.PutValue(divname);
                    a++;
                }
                else
                {
                    if (stri[0] != '1' && stri[0] != '2' && stri[0] != '3' && stri[0] != '4' && stri[0] != '5' && stri[0] != '6' 
                        && stri[0] != '7' && stri[0] != '8' && stri[0] != '9' && stri[1] != '0' && stri[1] != '1' && stri[1] != '2')
                    {
                        string post = stri;
                        cell = wrk2.Cells[c, 3];
                        cell.PutValue(post);
                        c++;
                    }
                    else
                    {
                        cell = wrk2.Cells[b, 1];
                        if (stri[0] == '1')
                            divid = 1;
                        if (stri[0] == '2')
                            divid = 2;
                        if (stri[0] == '3')
                            divid = 3;
                        if (stri[0] == '4')
                            divid = 4;
                        if (stri[0] == '5')
                            divid = 5;
                        if (stri[0] == '6')
                            divid = 6;
                        if (stri[0] == '7')
                            divid = 7;
                        if (stri[0] == '8')
                            divid = 8;
                        if (stri[0] == '9')
                            divid = 9;
                        if (stri[1] == '0')
                            divid = 10;
                        if (stri[1] == '1')
                            divid = 11;
                        if (stri[1] == '2')
                            divid = 12;
                        cell.PutValue(divid);
                        string sub = stri.Substring(stri.LastIndexOf('.') + 2);
                        cell = wrk2.Cells[b, 2];
                        cell.PutValue(sub);
                        b++;
                    }
                }

                for (int j = 1; j <= cols; j++)
                {
                    if (wrk1.Cells[i, j].Value != null)
                    {
                        if (!string.IsNullOrEmpty(wrk1.Cells[i, j].Value.ToString()))
                        {
                            string strij = wrk1.Cells[i, j].Value.ToString();

                            if (j == 1)
                            {
                                int co = 7;

                                foreach(string name in strij.Split(' '))
                                {
                                    cell = wrk2.Cells[e, co];
                                    cell.PutValue(name);
                                    co++;
                                }
                                e++;
                            }

                            if (j == 2)
                            {
                                cell = wrk2.Cells[e - 1, 10];
                                cell.PutValue(strij);
                            }
                            if (j == 3)
                            {
                                cell = wrk2.Cells[e - 1, 11];
                                cell.PutValue(strij);
                            }
                            if (j == 4)
                            {
                                cell = wrk2.Cells[e - 1, 12];
                                cell.PutValue(strij);
                            }
                            if (j == 5)
                            {
                                cell = wrk2.Cells[e - 1, 13];
                                cell.PutValue(strij);
                            }
                        }
                    }
                }
            }
            wb.Save("Орг.структура.xlsx", SaveFormat.Xlsx);
        }
    }
}
