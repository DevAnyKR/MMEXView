using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MMEXView.Data.Options
{
    internal class OptionsSql
    {
        protected OptionsSql() { }
        public static string Select_All => @"
SELECT *
FROM INFOTABLE_V1
ORDER BY INFONAME ASC
";
        public static string Select_InfoName => @"
SELECT *
FROM INFOTABLE_V1
WHERE INFONAME = @INFONAME
ORDER BY INFONAME ASC
";
    }
}
