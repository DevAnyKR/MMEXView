using MMEXView.Data.Options;

namespace MMEXView.Data.Transactions
{
    internal class TransactionsSql
    {
        protected TransactionsSql() { }
        protected static string CATEG_DELIMITER
        {
            get
            {
                OptionsItem infoTableItem = new();
                return OptionsDac.GetValue(infoTableItem.CATEG_DELIMITER).TypedValue;
            }
        }

        /* WITH WST
         * 분할 거래에서 범주 이름을 JOIN한 결과이다.
         * 
         * WTAG
         * TAG 이름을 JOIN한 결과이다.
         *
         * Case ~ When ~ Then ~ Else ~ End
         * 조건에 따라 필드의 값을 선택한다.
         * 
         * GROUP_CONCAT(a, b)
         * a 문자열을 그룹화할 때 b를 구분 기호로 한다.
         */
        private static string PreSelectFrom => $@"
WITH WST as (
     SELECT TRANSID, PCATEG.CATEGNAME || '{CATEG_DELIMITER}' || CATEG.CATEGNAME as CATEGFULLNAME, A.NOTES as SPLITNOTES
     FROM SPLITTRANSACTIONS_V1 A
     LEFT JOIN CATEGORY_V1 CATEG ON A.`CATEGID` = CATEG.CATEGID
     LEFT JOIN CATEGORY_V1 PCATEG ON CATEG.`PARENTID` = PCATEG.CATEGID
),
WTAG as (
     SELECT REFID, TAGS.TAGNAME as TAGNAME
     FROM TAGLINK_V1 A
     LEFT JOIN TAG_V1 TAGS ON A.`TAGID` = TAGS.TAGID
)

SELECT
    A.*,
    ACC.ACCOUNTNAME,
    TOACC.ACCOUNTNAME AS TOACCOUNTNAME,
    Case
        When TRANSCODE ='Transfer' Then '> ' || TOACC.ACCOUNTNAME
        Else PAYEE.PAYEENAME
    End as PAYEENAME,
    Case
        When TRANSCODE != 'Deposit' Then CAST(A.TRANSAMOUNT AS REAL)
    End as WITHDRAWAL, 
    Case
        When TRANSCODE = 'Deposit' Then CAST(A.TRANSAMOUNT AS REAL)
    End as DEPOSIT, 
    CATEG.PARENTID,
    CATEG.CATEGNAME,
    PCATEG.CATEGNAME AS PCATEGNAME,
    Case
        When Length(GROUPCATEG) > 0 Then GROUPCATEG
        When Length(PCATEG.CATEGNAME) > 0 Then PCATEG.CATEGNAME || '{CATEG_DELIMITER}' || CATEG.CATEGNAME
        Else CATEG.CATEGNAME
    End as CATEGFULLNAME,
    GROUPTAG,
    ST.GROUPSPLITNOTES
FROM   CHECKINGACCOUNT_V1 A    
    LEFT JOIN ACCOUNTLIST_V1 ACC ON A.`ACCOUNTID` = ACC.ACCOUNTID
    LEFT JOIN ACCOUNTLIST_V1 TOACC ON A.`TOACCOUNTID` = TOACC.ACCOUNTID
    LEFT JOIN PAYEE_V1 PAYEE ON A.`PAYEEID` = PAYEE.PAYEEID
    LEFT JOIN CATEGORY_V1 CATEG ON A.`CATEGID` = CATEG.CATEGID
    LEFT JOIN CATEGORY_V1 PCATEG ON CATEG.`PARENTID` = PCATEG.CATEGID
    LEFT JOIN (SELECT TRANSID, ' + ' || GROUP_CONCAT(CATEGFULLNAME, ', ') AS GROUPCATEG, GROUP_CONCAT(SPLITNOTES, char(13) || char(10)) AS GROUPSPLITNOTES FROM WST GROUP BY TRANSID) ST ON A.TRANSID = ST.TRANSID
    LEFT JOIN (SELECT REFID, GROUP_CONCAT(TAGNAME, ', ') AS GROUPTAG FROM WTAG GROUP BY REFID) TAGS ON A.TRANSID = TAGS.REFID
";
        private static string All_Where => @"
where DELETEDTIME = ''          
";
        private static string All_Where_TRANSDATE => @"
where DELETEDTIME = ''
    and (TRANSDATE BETWEEN @FROMTRANSDATE AND @TOTRANSDATE)
";
        private static string All_Where_Filters => @"
where DELETEDTIME = ''
    AND (@FROMTRANSDATE IS NULL OR TRANSDATE BETWEEN @FROMTRANSDATE AND @TOTRANSDATE)
";

        private static string orderBy_TRANSDATE_desc => @"
ORDER BY A.TRANSDATE DESC
";

        public static string All => string.Concat(PreSelectFrom, All_Where, orderBy_TRANSDATE_desc);
        public static string All_TRANSDATE => string.Concat(PreSelectFrom, All_Where_TRANSDATE, orderBy_TRANSDATE_desc);
        public static string All_Filters => string.Concat(PreSelectFrom, All_Where_Filters, orderBy_TRANSDATE_desc);

        public static string Favorites => "";
        public static string BankAccounts => "";
        public static string CreditCardAccounts => "";
        public static string CashAccounts => "";
        public static string TermAccounts => "";

    }
}
