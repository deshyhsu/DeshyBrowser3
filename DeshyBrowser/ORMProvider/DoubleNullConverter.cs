using System;

namespace DBService.ORMProvider.TypeConverters
{
    public class DoubleNullConverter : ITypeConverter
    {
        public object Convert(object ValueToConvert)
        {
            if (ValueToConvert == null || ValueToConvert == DBNull.Value)
                return null;

            return System.Convert.ToDouble(ValueToConvert);
        }
    }
}
