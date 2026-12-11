using System.Drawing;

using MMEXView.Externals.Data;

using Newtonsoft.Json;
namespace MMEXView.Data.Options
{
    /// <summary>
    /// Data Type, Value Class
    /// </summary>
    internal class OptionsItem
    {
        public OptionsItem()
        {
            TableName = "CHECKINGACCOUNT_V1";
            INFONAME = new("INFONAME");
            INFOVALUE = new("INFOVALUE");
            DATAVERSION = new("DATAVERSION");
            MMEXVERSION = new("MMEXVERSION");
            DATEFORMAT = new("DATEFORMAT");
            LOCALE = new("LOCALE");
            FINANCIAL_YEAR_START_MONTH = new("FINANCIAL_YEAR_START_MONTH");
            FINANCIAL_YEAR_START_DAY = new("FINANCIAL_YEAR_START_DAY");
            THEMES_DIALOG_SIZE = new("THEMES_DIALOG_SIZE");
            WEBAPPURL = new("WEBAPPURL");
            WEBAPPGUID = new("WEBAPPGUID");
            CATEG_DELIMITER = new("CATEG_DELIMITER");
            BUDGET_DAYS_OFFSET = new("BUDGET_DAYS_OFFSET");
            REPORTING_FIRSTDAY = new("REPORTING_FIRSTDAY");
            USER_COLOR1 = new("USER_COLOR1") { IsRequireParse = true, CallbackParser = stringToColor };
            USER_COLOR2 = new("USER_COLOR2") { IsRequireParse = true, CallbackParser = stringToColor };
            USER_COLOR3 = new("USER_COLOR3") { IsRequireParse = true, CallbackParser = stringToColor };
            USER_COLOR4 = new("USER_COLOR4") { IsRequireParse = true, CallbackParser = stringToColor };
            USER_COLOR5 = new("USER_COLOR5") { IsRequireParse = true, CallbackParser = stringToColor };
            USER_COLOR6 = new("USER_COLOR6") { IsRequireParse = true, CallbackParser = stringToColor };
            USER_COLOR7 = new("USER_COLOR7") { IsRequireParse = true, CallbackParser = stringToColor };
            ATTACHMENTSFOLDER_win = new("ATTACHMENTSFOLDER:win");
            DELIMITER = new("DELIMITER");
            BUDGET_FILTER = new("BUDGET_FILTER");
            TRANSACTIONS_FILTER = new("TRANSACTIONS_FILTER");
            CHECK_FILTER_ALL_TRANSACTIONS = new("CHECK_FILTER_ID_-1") { IsRequireParse = true, CallbackParser = stringToJSON };
            SHOW_HIDDEN_CURRENCIES = new("SHOW_HIDDEN_CURRENCIES");
        }

        public Color stringToColor(object value)
        {
            string[] bytes = value.ToString().Split(',');
            return Color.FromArgb(bytes[0].ToInt32(), bytes[1].ToInt32(), bytes[2].ToInt32());
        }

        public string stringToJSON(object value)
        {
            var dynamic = JsonConvert.DeserializeObject<dynamic>(value.ToString());
            string filter = dynamic.FILTER;
            return filter;
        }

        // Default Struct
        public string TableName;
        public DataValue<string> INFONAME;
        public DataValue<string> INFOVALUE;

        // Data Struct
        public DataValue<string> DATAVERSION;
        public DataValue<string> MMEXVERSION;
        public DataValue<string> CREATEDATE;
        public DataValue<string> DATEFORMAT;
        public DataValue<string> CURRENCY_DIALOG_SIZE;
        public DataValue<long> BASECURRENCYID;
        public DataValue<string> USERNAME;
        public DataValue<bool> ISUSED;
        public DataValue<string> NAV_TREE_STATUS;
        public DataValue<string> CHECK_FILTER_ALL_TRANSACTIONS;
        public DataValue<string> CHECK_FILTER_ID_2;
        public DataValue<string> CHECK_FILTER_ID_3;
        public DataValue<string> CHECK_FILTER_ID_4;
        public DataValue<string> CHECK_FILTER_ID_5;
        public DataValue<string> CHECK_FILTER_ID_6;
        public DataValue<string> CHECK_FILTER_ID_7;
        public DataValue<string> CHECK_FILTER_ID_8;
        public DataValue<string> CHECK_FILTER_ID_9;
        public DataValue<string> CHECK_FILTER_ID_10;
        public DataValue<string> CHECK_FILTER_ID_11;
        public DataValue<string> CHECK_FILTER_ID_12;
        public DataValue<string> CHECK_FILTER_ID_13;
        public DataValue<string> CHECK_FILTER_ID_14;
        public DataValue<string> CHECK_FILTER_ID_15;
        public DataValue<string> CHECK_FILTER_ID_16;
        public DataValue<string> CHECK_FILTER_ID_17;
        public DataValue<string> CHECK_FILTER_ID_18;
        public DataValue<string> CHECK_FILTER_ID_19;
        public DataValue<string> CHECK_FILTER_ID_20;
        public DataValue<string> CHECK_FILTER_ID_21;
        public DataValue<string> CHECK_FILTER_ID_22;
        public DataValue<string> LOCALE;
        public DataValue<bool> USECURRENCYHISTORY;
        public DataValue<int> FINANCIAL_YEAR_START_MONTH;
        public DataValue<int> FINANCIAL_YEAR_START_DAY;
        public DataValue<string> THEMES_DIALOG_SIZE;
        public DataValue<string> WEBAPPURL;
        public DataValue<string> WEBAPPGUID;
        public DataValue<string> CATEG_DELIMITER;
        public DataValue<string> BUDGET_DAYS_OFFSET;
        public DataValue<string> REPORTING_FIRSTDAY;
        public DataValue<Color> USER_COLOR1;
        public DataValue<Color> USER_COLOR2;
        public DataValue<Color> USER_COLOR3;
        public DataValue<Color> USER_COLOR4;
        public DataValue<Color> USER_COLOR5;
        public DataValue<Color> USER_COLOR6;
        public DataValue<Color> USER_COLOR7;
        public DataValue<string> HOMEPAGE_INCEXP_RANGE;
        public DataValue<string> ATTACHMENTSFOLDER_win;
        public DataValue<bool> ATTACHMENTSDELETE;
        public DataValue<bool> ATTACHMENTSTRASH;
        public DataValue<bool> ATTACHMENTSDUPLICATE;
        public DataValue<string> STOCKURL;
        public DataValue<string> SHARE_PRECISION;
        public DataValue<string> DELIMITER;
        public DataValue<string> UID;
        public DataValue<string> BUDGET_FILTER;
        public DataValue<string> TRANSACTIONS_FILTER;
        public DataValue<bool> SHOW_HIDDEN_CURRENCIES;
        public DataValue<int> ACC_IMAGE_ID_21;
        public DataValue<string> HOME_PAGE_STATUS;
        public DataValue<string> REPORT_6;
    }

}
