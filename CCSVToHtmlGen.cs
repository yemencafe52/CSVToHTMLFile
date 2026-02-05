using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSVToHTMLFile
{
    class CCSVToHtmlGen
    {
        public bool Save(string srcPath,string dstPath ,string cafeName ="InternetCafeClub")
        {
            bool res = false;
           
            List<Card> cards = CSVToCardsList.GetCards(srcPath);

            if (cards.Count > 0)
            {
                StringBuilder sb = new StringBuilder();
                sb.Append("<html dir=\"rtl\">" +
                    "" +
                    "<style type=\"text/css\">table{page-break-inside:auto} tr{ page-break-inside:avoid; page-break-after:auto }</style>" +
                    "<table>");
                sb.Append("<tr>");

                int index = 0;
                foreach (Card c in cards)
                {
                    if (index >= 7)
                    {
                        sb.Append("</tr><tr>");
                        index = 0;
                    }

                    sb.Append($"<td style=\"text-align:center\"><table border=\"1px\"><tr><td style=\"text-align:center\" colspan=2 >{cafeName}</td></tr><tr><td style=\"text-align:center\" style=\"text-align:center\">الرقم</td><td style=\"text-align:center\" >{c.number}</td style=\"text-align:center\"></tr><tr><td style=\"text-align:center\" >السعر</td\"><td style=\"text-align:center\" >{c.prices}</td\"></tr><tr><td colspan=2 style=\"text-align:center;font-size:5%;\" >{((c.id).ToString("0000000#"))}</td style=\"text-align:center\"></tr></table border=\"1px\"></td>");

                    index++;
                }

                if (!(index >= 7))
                {
                    sb.Append("</tr>");
                }

                sb.Append("</table></html>");
                System.IO.File.WriteAllText(dstPath + ".html", sb.ToString());
                res = true;
            }
            return res;
        }

    }

    class CSVToCardsList
    {
        public static List<Card> GetCards(string srcPath)
        {
            List<Card> res = new List<Card>();

            try
            {
                string content = System.IO.File.ReadAllText(srcPath, Encoding.UTF8);
                string[] rows = content.Split(new char[] { '\r','\n' }, StringSplitOptions.RemoveEmptyEntries);

                foreach(string r in rows)
                {
                    string[] ar = r.Split(new char[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
                    res.Add(new Card() { id = int.Parse(ar[0].ToString()), number = int.Parse(ar[1].ToString()), prices = double.Parse(ar[2].ToString()), validation = int.Parse(ar[3].ToString()) });
                }
            }
            catch
            {
                res.Clear();
            }

            return res;
        }
    }
}
