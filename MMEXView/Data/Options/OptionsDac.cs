using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Runtime.Caching;

using MMEXView.Externals.Data;

namespace MMEXView.Data.Options
{
    internal class OptionsDac
    {
        private static readonly MemoryCache _cache = MemoryCache.Default;

        internal OptionsDac()
        {
        }
        /// <summary>
        /// 지정한 Value 형식의 값을 쿼리 후, Value 형식의 개체를 반환합니다.
        /// </summary>
        /// <typeparam name="T">Value 형식</typeparam>
        /// <param name="value">Value 개체</param>
        /// <returns></returns>
        public static DataValue<T> GetValue<T>(DataValue<T> value)
        {
            value.EditValue = GetDataRowbyInfoName(value.Name)?["INFOVALUE"];
            return value;
        }
        /// <summary>
        /// 지정한 이름의 값을 반환합니다.
        /// </summary>
        /// <param name="infoName">INFONAME 값</param>
        /// <returns>INFOVALUE 값</returns>
        public string GetValue(string infoName)
        {
            return GetDataRowbyInfoName(infoName)["INFOVALUE"].ToString();
        }
        // TODO add items
        public static OptionsItem GetItems()
        {
            OptionsItem item = new();
            DataTable dt = GetAll();

            Dictionary<string, object> dic = new Dictionary<string, object>();
            foreach (DataRow row in dt.Rows)
            {
                dic[row[item.INFONAME.Name].ToString()] = row[item.INFOVALUE.Name];
            }

            item.DATAVERSION.EditValue = dic[item.DATAVERSION.Name];
            item.MMEXVERSION.EditValue = dic[item.MMEXVERSION.Name];
            item.DATEFORMAT.EditValue = dic[item.DATEFORMAT.Name];
            item.LOCALE.EditValue = dic[item.LOCALE.Name];
            return item;
        }

        public static DataTable GetAll()
        {
            DataTable dt = null;
            try
            {
                dt = SqliteHelper.DataAdapterSelectCommand(OptionsSql.Select_All);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"{ex.Message}", "DataAdapterSelectCommand");
            }
            return dt;
        }
        public static DataRow GetDataRowbyInfoName(string infoName)
        {
            OptionsItem item = new();
            DataRow dr = null;
            try
            {
                SQLiteParameter[] @params =
                {
                    new SQLiteParameter("@INFONAME", item.INFONAME.DbType)
                    {
                        Value = infoName
                    }
                };
                DataTable dt = SqliteHelper.DataAdapterSelectCommand(OptionsSql.Select_InfoName, @params);

                if (dt.Rows.Count > 0)
                {
                    return dt.Rows[0];
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"{ex.Message}", "DataAdapterSelectCommand");
            }
            return dr;
        }
        #region Custom Method
        public static Color GetColorbyUserColor(int id)
        {
            OptionsItem infoTableItem = new();

            return id switch
            {
                1 => GetCachedColor("USER_COLOR1", infoTableItem.USER_COLOR1),
                2 => GetCachedColor("USER_COLOR2", infoTableItem.USER_COLOR2),
                3 => GetCachedColor("USER_COLOR3", infoTableItem.USER_COLOR3),
                4 => GetCachedColor("USER_COLOR4", infoTableItem.USER_COLOR4),
                5 => GetCachedColor("USER_COLOR5", infoTableItem.USER_COLOR5),
                6 => GetCachedColor("USER_COLOR6", infoTableItem.USER_COLOR6),
                7 => GetCachedColor("USER_COLOR7", infoTableItem.USER_COLOR7),
                _ => Color.Transparent,
            };
        }

        private static Color GetCachedColor(string cacheKey, DataValue<Color> defaultValue)
        {
            if (_cache.Get(cacheKey) is Color cachedColor)
                return cachedColor;

            var color = OptionsDac.GetValue(defaultValue).TypedValue;
            _cache.Set(cacheKey, color, DateTimeOffset.Now.AddMinutes(30)); // 30분 캐시
            return color;
        }
        #endregion
    }
}