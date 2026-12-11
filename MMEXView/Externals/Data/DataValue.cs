using System;
using System.Collections.Generic;
using System.Data;

namespace MMEXView.Externals.Data
{
    /*
     * Update: 2023-05-18
     */

    /// <summary>
    /// 레코드의 데이터와 컬럼 정보를 포함합니다.
    /// </summary>
    /// <typeparam name="T">데이터 형식</typeparam>
    public record DataValue<T> : IComparable<DataValue<T>>
    {
        public DataValue(string name)
        {
            Name = name;
        }
        /// <summary>
        /// 컬럼명. Column Name
        /// </summary>
        public string Name { get; private set; }
    /// <summary>
    /// 파라미터 이름을 가져옵니다. Parameter Name
    /// </summary>
    public string ParamName { get => $"@{Name}"; }
    /// <summary>
    /// 데이터 값. for TypedValue
    /// </summary>
    protected T fEditValue;
    /// <summary>
    /// 객체 형식의 값을 저장하거나 가져옵니다. Object Value
    /// </summary>
    public virtual object EditValue
    {
        get => fEditValue;
        set
        {
            if (value == DBNull.Value)
            {
                fEditValue = default;
            }
            else if (CSType.IsGenericType && CSType.GetGenericTypeDefinition().Equals(typeof(Nullable<>)))
            {
                if (value == null)
                {
                    fEditValue = default(T);
                }
                else
                {
                    var parseData = value;
                    if (IsRequireParse)
                    {
                        if (CallbackParser is null) throw new NoNullAllowedException("CallbackParser is null");
                        parseData = CallbackParser(value);
                    }
                    fEditValue = (T)Convert.ChangeType(parseData, Nullable.GetUnderlyingType(CSType));
                }
            }
            else
            {
                var parseData = value;
                if (IsRequireParse)
                {
                    if (CallbackParser is null) throw new NoNullAllowedException("CallbackParser is null");
                    parseData = CallbackParser(value);
                }
                fEditValue = (T)Convert.ChangeType(parseData, CSType);
            }
            if (!AllowDBNull && fEditValue == null)
            {
                if (CSType == typeof(string))
                    fEditValue = (T)(object)string.Empty;
                else if (typeof(T).IsValueType)
                    throw new NoNullAllowedException("Null 값을 허용하지 않습니다.");
            }
        }
    }
    /// <summary>
    /// 형식화된 값을 저장하거나 가져옵니다. Typed Value
    /// </summary>
    public virtual T TypedValue { get => fEditValue; set => fEditValue = value; }
    /// <summary>
    /// DB 형식의 값을 가져옵니다. DB Typed Value
    /// </summary>
    public object DbValue { get => (object)fEditValue ?? DBNull.Value; }
    /// <summary>
    /// 데이터 길이. Data Length
    /// </summary>
    public int DbSize { get; set; }
    /// <summary>
    /// C# 데이터 형식을 가져옵니다. C# Type
    /// </summary>
    public Type CSType { get => typeof(T); }
    /// <summary>
    /// DB 데이터 형식을 저장하거나 가져옵니다. DB Type
    /// </summary>
    public DbType DbType { get; set; }
    /// <summary>
    /// Null 값 허용 여부. Allow DB Nullable
    /// </summary>
    public bool AllowDBNull { get; set; }
    /// <summary>
    /// 테이블 형식. DataColumn
    /// </summary>
    public DataColumn DataColumn { get; set; }
    /// <summary>
    /// 설명. Description
    /// </summary>
    public string Description { get; set; }

    public bool IsRequireParse { get; set; }
    public Func<object, T> CallbackParser { get; set; }

    int IComparable<DataValue<T>>.CompareTo(DataValue<T> other)
    {
        if (other == null) throw new ArgumentNullException("other");

        if (CSType == other.CSType)
        {
            if (EqualityComparer<T>.Default.Equals(fEditValue, other.fEditValue))
            {
                return 0;
            }
            else
            {
                return -1;
            }
        }
        else
        {
            return -1;
        }
    }
}
}
