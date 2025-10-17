using System;

namespace DBService.ORMProvider.TypeConverters
{
    public class DateTimeConverter : ITypeConverter
    {
        public object Convert(object ValueToConvert)
        {
            //if (ValueToConvert == null || ValueToConvert == DBNull.Value)
            //    return null;

            return ValueToConvert as DateTime?;
        }
    }
}
