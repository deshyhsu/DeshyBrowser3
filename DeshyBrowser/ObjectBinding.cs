using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Reflection;

namespace DBService.ORMProvider
{
    public class ObjectBinding
    {
        public void DoObjectBinding<T>(ref IDataReader reader, ref T entity)
        {
            for (int field = 0; field < reader.FieldCount; field++)
            {

                PropertyInfo property = entity.GetType().GetProperty(reader.GetName(field), BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance); //Reflection
                if (property != null)
                {

                    Type propType = property.PropertyType;
                    TypeConverters.ITypeConverter typeConverter = TypeConverters.TypeConverterFactory.GetConvertType(propType);
                    if (typeConverter.Convert(reader.GetValue(field)) == null && !(Nullable.GetUnderlyingType(propType) == null))
                    {
                        property.SetValue(entity, null, null);
                    }
                    else
                    {
                        property.SetValue(entity, Convert.ChangeType(typeConverter.Convert(reader.GetValue(field)), Nullable.GetUnderlyingType(propType) ?? propType), null);
                    }
                }
            }
        }
    }
}
