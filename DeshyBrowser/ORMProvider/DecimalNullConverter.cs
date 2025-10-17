using System;

namespace DBService.ORMProvider.TypeConverters
{
    public class DecimalNullConverter : ITypeConverter
    {
        public object Convert(object ValueToConvert)
        {
            if (ValueToConvert == null || ValueToConvert == DBNull.Value)
                return null;

            return System.Convert.ToDecimal(ValueToConvert);
        }
    }
}
