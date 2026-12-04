using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace AutoMapper
{
    internal class Mapper
    {
        private static object MapList(object source, PropertyInfo target)
        {
            Type sourceType = source.GetType();
            // 我怎麼知道這個集合可以放甚麼類型?=> 取得泛型類型
            var arg = target.PropertyType.GetGenericArguments()[0];
            // 取得空泛型
            var typeDefinition = target.PropertyType.GetGenericTypeDefinition();
            // 製作List<類型>
            Type destListType = typeDefinition.MakeGenericType(arg);
            // 創建 List<類型> instance
            object list = Activator.CreateInstance(destListType);
            // 取得迭代器
            MethodInfo enumeratorMethod = sourceType.GetMethod("GetEnumerator");
            IEnumerator enumerator = (IEnumerator)enumeratorMethod.Invoke(source, null);
            while (enumerator.MoveNext())
            {
                object c = enumerator.Current;
                MethodInfo methodAdd = target.PropertyType.GetMethod("Add");
                if (sourceType.GetGenericArguments()[0] == typeof(string))
                {
                    if (target.PropertyType.GetGenericArguments()[0] == typeof(string)) //string to string
                    {
                        methodAdd.Invoke(list, new object[] { c });
                    }
                    else //string to else
                    {
                        MethodInfo methodInfo = arg.GetMethod("Parse", new Type[] { typeof(string) });
                        var value = methodInfo.Invoke(null, new object[] { c });
                        methodAdd.Invoke(list, new object[] { value });

                    }
                }
                //else to string
                else if (target.PropertyType.GetGenericArguments()[0] == typeof(string))
                {
                    methodAdd.Invoke(list, new object[] { c.ToString() });

                }
                else //else to else
                {
                    string cc = c.ToString();
                    //ex: int.Parse 方法
                    MethodInfo methodInfo = arg.GetMethod("Parse", new Type[] { typeof(string) });
                    var value = methodInfo.Invoke(null, new object[] { cc });

                    //加進list方法
                    methodAdd.Invoke(list, new object[] { value });
                }
            }

            return list;
        }
        private static object MapArray(object source, PropertyInfo target)
        {
            // 他是哪一類型的陣列?
            Type elementType = source.GetType().GetElementType();
            Type destElementType = target.PropertyType.GetElementType();

            Array array = (Array)source;
            // 陣列有多少筆資料
            int sourceLength = array.Length;
            //製作陣列
            Array destArray = Array.CreateInstance(destElementType, sourceLength);

            // 將來源陣列的內容移轉到目標陣列
            for (int i = 0; i < sourceLength; i++)
            {
                Object obj = array.GetValue(i);
                if (elementType == typeof(string))
                {
                    //string to string
                    if (destElementType == typeof(string))
                    { destArray.SetValue(obj, i); }
                    //string to else
                    else
                    {
                        MethodInfo methodInfo = destElementType.GetMethod("Parse", new Type[] { typeof(string) });
                        var value = methodInfo.Invoke(null, new Object[] { obj });
                        destArray.SetValue(value, i);
                    }
                }
                //else to string
                else if (destElementType == typeof(string))
                {
                    destArray.SetValue(obj.ToString(), i);
                }
                //else to else
                else
                {
                    string objF = obj.ToString();
                    MethodInfo methodInfo = destElementType.GetMethod("Parse", new Type[] { typeof(string) });
                    var value = methodInfo.Invoke(null, new Object[] { objF });
                    destArray.SetValue(value, i);

                }
            }
            return destArray;

        }
        private static object MapDict(object source, PropertyInfo target)
        {
            Type sType = source.GetType();
            Type tType = target.PropertyType;
            // 取得Key Value泛型類型
            var argKey = tType.GetGenericArguments()[0];
            var argValue = tType.GetGenericArguments()[1];
            // 取得空泛型
            Type tDictsType = tType.GetGenericTypeDefinition().MakeGenericType(argKey, argValue);
            // 製作Dictionary<類型,類型> instance
            object tDicts = Activator.CreateInstance(tDictsType);
            // 取得迭代器
            MethodInfo enumeratorMethod = sType.GetMethod("GetEnumerator");
            IEnumerator enumerator = (IEnumerator)enumeratorMethod.Invoke(source, null);

            while (enumerator.MoveNext())
            {
                object obj = enumerator.Current;
                object objKey = obj.GetType().GetProperty("Key").GetValue(obj);
                object objValue = obj.GetType().GetProperty("Value").GetValue(obj);
                MethodInfo addMethod = tType.GetMethod("Add");
                addMethod.Invoke(tDicts, new object[] { objKey, objValue });
            }
            return tDicts;
        }
        public static TTarget Map<TSource, TTarget>(TSource data) where TTarget : class, new()
        {

            TTarget target = new TTarget();


            data.GetType().GetProperties().ToList().ForEach(x =>
            {
                var t = target.GetType().GetProperty(x.Name);

                // 我怎麼知道他是List(集合)?
                bool isListSource = x.PropertyType.GetInterfaces().Any(y => y.IsGenericType
                && y.GetGenericTypeDefinition() == typeof(IEnumerable<>)
                && x.PropertyType != typeof(string));
                bool isListTarget = t.PropertyType.GetInterfaces().Any(y => y.IsGenericType
                && y.GetGenericTypeDefinition() == typeof(IEnumerable<>)
                && t.PropertyType != typeof(string));

                // 如何知道他是陣列?
                bool isArraySource = x.PropertyType.IsArray;
                bool isArrayTarget = t.PropertyType.IsArray;

                //如何知道他是字典
                bool isDictsSource = x.PropertyType.GetInterfaces().Any(y => y == typeof(IDictionary));
                bool isDictsTarget = t.PropertyType.GetInterfaces().Any(y => y == typeof(IDictionary));


                if (isArraySource && isArrayTarget)
                {
                    t.SetValue(target, MapArray(x.GetValue(data), t));
                }
                else if (isDictsSource && isDictsTarget)
                {
                    t.SetValue(target, MapDict(x.GetValue(data), t));
                }
                else if (isListSource && isListTarget)
                {
                    t.SetValue(target, MapList(x.GetValue(data), t));
                }


                else
                {
                    string result = x.GetValue(data).ToString().ToLower();
                    if (x.PropertyType.IsEnum)
                    {
                        var result2 = Enum.Parse(x.PropertyType, result);
                        if (t.PropertyType == typeof(int))
                        {
                            t.SetValue(target, (int)result2);
                        }
                        else if (t.PropertyType == typeof(string))
                        {
                            t.SetValue(target, result2.ToString());
                        }
                        else if (t.PropertyType.IsEnum)
                        {
                            t.SetValue(target, result2);
                        }
                    }
                    else if (t.PropertyType == typeof(string))
                    {
                        t.SetValue(target, result);
                    }
                    else if (t.PropertyType.IsEnum)
                    {
                        t.SetValue(target, Enum.Parse(t.PropertyType, result));
                    }
                    else //非string to string
                    {
                        Type destType = t.PropertyType;
                        MethodInfo methodInfo = destType.GetMethod("Parse", new Type[] { typeof(string) });
                        var value = methodInfo.Invoke(null, new object[] { result });
                        t.SetValue(target, value);
                    }
                }


            });


            return target;
        }
    }
}
