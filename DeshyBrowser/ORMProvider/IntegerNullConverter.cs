using System;

namespace DBService.ORMProvider.TypeConverters
{
    public class IntegerNullConverter : ITypeConverter
    {
        public object Convert(object ValueToConvert) 
        {
            if (ValueToConvert == null || ValueToConvert == DBNull.Value)
                return null;

            return System.Convert.ToInt32(ValueToConvert);
        }
    }
}
