using System;

namespace DBService.ORMProvider.TypeConverters
{
    public class LongNullConverter : ITypeConverter
    {
        public object Convert(object ValueToConvert)
        {
            if (ValueToConvert == null || ValueToConvert == DBNull.Value)
                return null;

            return System.Convert.ToInt64(ValueToConvert);
        }
    }
}
