namespace ERP.Repository
{
    using ERP.Repository.Model;
    //public static class _ValueComparison
    //{
    //    /// <summary>
    //    /// Old variable and New Variable is just used for value comparison
    //    /// but for the logging purpose, the value will be stored.
    //    /// </summary>
    //    /// <typeparam name="T"></typeparam>
    //    /// <param name="oldVariable"></param>
    //    /// <param name="oldValue"></param>
    //    /// <param name="newVariable"></param>
    //    /// <param name="newValue"></param>
    //    /// <param name="fieldName"></param>
    //    /// <param name="changeLog"></param>
    //    /// <returns></returns>
    //    public static T? IsUpdatedValue<T>(T? oldVariable, T? oldValue, T? newVariable, T? newValue, string fieldName, ref ChangeLog changeLog, string? reference, string? entryType)
    //    {
    //        if (!EqualityComparer<T>.Default.Equals(oldVariable, newVariable))
    //        {
    //            string? oldValueString = oldValue?.ToString();
    //            string? newValueString = newValue?.ToString();

    //            // Check if the type is an integer and format accordingly
    //            if (oldValue is int oldInt && newValue is int newInt)
    //            {
    //                oldValueString = oldInt.ToString("N0");
    //                newValueString = newInt.ToString("N0");
    //            }
    //            else if (oldValue is double oldDouble && newValue is double newDouble)
    //            {
    //                oldValueString = oldDouble.ToString("N0"); // Format for double values
    //                newValueString = newDouble.ToString("N0");
    //            }

    //            changeLog.Details.Add(new ChangeLogDetail
    //            {
    //                VariableName = fieldName,
    //                OldValue = oldValueString,
    //                NewValue = newValueString,
    //                Type = Common.ChangeLogType.UPDATE,
    //                Reference = reference,
    //                EntryType = entryType,
    //            });
    //            return newVariable;
    //        }
    //        return oldVariable;
    //    }
    //}

    //public static class _ValueComparison
    //{
    //    public static T? IsUpdatedValue<T>(
    //        T? oldVariable,
    //        T? oldValue,
    //        T? newVariable,
    //        T? newValue,
    //        string fieldName,
    //        ref ChangeLog changeLog,
    //        string? reference,
    //        string? entryType)
    //    {
    //        // Convert both values to display strings
    //        string? oldValueString = ConvertValueToString(oldValue);
    //        string? newValueString = ConvertValueToString(newValue);

    //        // Check if actual values changed
    //        if (!Equals(oldVariable, newVariable))
    //        {
    //            changeLog.Details.Add(new ChangeLogDetail
    //            {
    //                VariableName = fieldName,
    //                OldValue = oldValueString,
    //                NewValue = newValueString,
    //                Type = Common.ChangeLogType.UPDATE,
    //                Reference = reference,
    //                EntryType = entryType,
    //            });

    //            return newVariable;
    //        }

    //        return oldVariable;
    //    }

    //    // Converts simple types normally; complex types to JSON
    //    private static string? ConvertValueToString(object? value)
    //    {
    //        if (value == null)
    //            return null;

    //        System.Type type = value.GetType();

    //        // If simple type → return ToString()
    //        if (IsSimpleType(type))
    //        {
    //            if (value is int intVal)
    //                return intVal.ToString("N0");

    //            if (value is double dblVal)
    //                return dblVal.ToString("N0");

    //            return value.ToString();
    //        }

    //        // For complex objects → return JSON
    //        return JsonSerializer.Serialize(value, new JsonSerializerOptions
    //        {
    //            WriteIndented = true
    //        });
    //    }

    //    private static bool IsSimpleType(System.Type type)
    //    {
    //        return type.IsPrimitive ||
    //               type.IsEnum ||
    //               type == typeof(string) ||
    //               type == typeof(DateTime) ||
    //               type == typeof(decimal) ||
    //               type == typeof(Guid);
    //    }
    //}

    //using System.Text.Json;

    //public static class _ValueComparison
    //{
    //    public static T? IsUpdatedValue<T>(
    //        T? oldVariable,
    //        T? oldValue,
    //        T? newVariable,
    //        T? newValue,
    //        string fieldName,
    //        ref ChangeLog changeLog,
    //        string? reference,
    //        string? entryType)
    //    {
    //        bool isChanged = !AreObjectsEqual(oldVariable, newVariable);

    //        if (isChanged)
    //        {
    //            changeLog.Details.Add(new ChangeLogDetail
    //            {
    //                VariableName = fieldName,
    //                OldValue = ConvertValueToString(oldValue),
    //                NewValue = ConvertValueToString(newValue),
    //                Type = Common.ChangeLogType.UPDATE,
    //                Reference = reference,
    //                EntryType = entryType,
    //            });

    //            return newVariable;
    //        }

    //        return oldVariable;
    //    }

    //    // 🔥 Deep comparison handler
    //    private static bool AreObjectsEqual<T>(T? obj1, T? obj2)
    //    {
    //        if (obj1 == null && obj2 == null)
    //            return true;

    //        if (obj1 == null || obj2 == null)
    //            return false;

    //        var type = typeof(T);

    //        // Simple types → direct comparison
    //        if (IsSimpleType(type))
    //            return Equals(obj1, obj2);

    //        // Complex types → JSON deep comparison
    //        var options = new JsonSerializerOptions
    //        {
    //            WriteIndented = false,
    //            PropertyNamingPolicy = null
    //        };

    //        string json1 = JsonSerializer.Serialize(obj1, options);
    //        string json2 = JsonSerializer.Serialize(obj2, options);

    //        return json1 == json2;
    //    }

    //    // Converts values to display format
    //    private static string? ConvertValueToString(object? value)
    //    {
    //        if (value == null)
    //            return null;

    //        System.Type type = value.GetType();

    //        if (IsSimpleType(type))
    //        {
    //            if (value is int intVal)
    //                return intVal.ToString("N0");

    //            if (value is double dblVal)
    //                return dblVal.ToString("N0");

    //            if (value is decimal decVal)
    //                return decVal.ToString("N0");

    //            if (value is DateTime dateVal)
    //                return dateVal.ToString("dd-MMM-yyyy");

    //            return value.ToString();
    //        }

    //        return JsonSerializer.Serialize(value, new JsonSerializerOptions
    //        {
    //            WriteIndented = true
    //        });
    //    }

    //    private static bool IsSimpleType(System.Type type)
    //    {
    //        return type.IsPrimitive ||
    //               type.IsEnum ||
    //               type == typeof(string) ||
    //               type == typeof(DateTime) ||
    //               type == typeof(decimal) ||
    //               type == typeof(Guid);
    //    }
    //}


    using ERP.Common.Helper;
    using System.Reflection;
    using System.Text.Json;

    public static class _ValueComparison
    {
        public static T? IsUpdatedValue<T>(
            T? oldVariable,
            T? oldValue,
            T? newVariable,
            T? newValue,
            string fieldName,
            ref ChangeLog changeLog,
            string? reference,
            string? entryType)
        {
            // Return the incoming value UNCHANGED: document updates (HeaderRepo.Update) rely on it to tell an edited line
            // from a removed one. Shifting dates here (+5h, 21 Oct 2026) soft-deleted every edited line of old documents
            // (STM-1435). Pakistan time is for display only - see ConvertDateToString.
            if (AreObjectsEqual(oldVariable, newVariable))
                return oldVariable;

            // If simple type → normal logging
            if (IsSimpleType(typeof(T)))
            {
                AddChangeLog(
                    fieldName,
                    ConvertValueToString(oldValue),
                    ConvertValueToString(newValue),
                    ref changeLog,
                    reference,
                    entryType);

                return newVariable;
            }

            // If List → compare items
            if (oldVariable is System.Collections.IEnumerable oldList &&
                newVariable is System.Collections.IEnumerable newList &&
                !(oldVariable is string))
            {
                CompareLists(
                    oldList.Cast<object?>().ToList(),
                    newList.Cast<object?>().ToList(),
                    fieldName,
                    ref changeLog,
                    reference,
                    entryType);

                return newVariable;
            }

            // Complex single object
            CompareObjects(
                oldVariable,
                newVariable,
                fieldName,
                ref changeLog,
                reference,
                entryType);

            return newVariable;
        }

        // ---------------- LIST COMPARISON ----------------

        private static void CompareLists(
            List<object?> oldList,
            List<object?> newList,
            string fieldName,
            ref ChangeLog changeLog,
            string? reference,
            string? entryType)
        {
            int max = Math.Max(oldList.Count, newList.Count);

            for (int i = 0; i < max; i++)
            {
                var oldItem = i < oldList.Count ? oldList[i] : null;
                var newItem = i < newList.Count ? newList[i] : null;

                if (oldItem == null && newItem != null)
                {
                    AddChangeLog($"{fieldName}[{i}]",
                        null,
                        JsonSerializer.Serialize(newItem),
                        ref changeLog,
                        reference,
                        entryType);
                    continue;
                }

                if (oldItem != null && newItem == null)
                {
                    AddChangeLog($"{fieldName}[{i}]",
                        JsonSerializer.Serialize(oldItem),
                        null,
                        ref changeLog,
                        reference,
                        entryType);
                    continue;
                }

                // ✅ If list items are simple types, log directly
                if (oldItem != null && IsSimpleType(oldItem.GetType()))
                {
                    if (!Equals(oldItem, newItem))
                    {
                        AddChangeLog($"{fieldName}[{i}]",
                            ConvertValueToString(oldItem),
                            ConvertValueToString(newItem),
                            ref changeLog,
                            reference,
                            entryType);
                    }
                    continue;
                }

                CompareObjects(
                    oldItem,
                    newItem,
                    $"{fieldName}[{i}]",
                    ref changeLog,
                    reference,
                    entryType);
            }
        }

        // ---------------- OBJECT PROPERTY COMPARISON ----------------

        private static void CompareObjects(
            object? oldObj,
            object? newObj,
            string parentField,
            ref ChangeLog changeLog,
            string? reference,
            string? entryType)
        {
            if (oldObj == null || newObj == null) return;

            // ✅ If simple type, log directly and stop — do NOT reflect into it
            if (IsSimpleType(oldObj.GetType()))
            {
                if (!Equals(oldObj, newObj))
                {
                    AddChangeLog(
                        parentField,
                        ConvertValueToString(oldObj),
                        ConvertValueToString(newObj),
                        ref changeLog,
                        reference,
                        entryType);
                }
                return;
            }

            // ✅ Skip indexed properties to avoid "Parameter Count Mismatch"
            var properties = oldObj.GetType()
                .GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Where(p => p.GetIndexParameters().Length == 0);

            foreach (var prop in properties)
            {
                var oldVal = prop.GetValue(oldObj);
                var newVal = prop.GetValue(newObj);

                if (Equals(oldVal, newVal)) continue;

                if (oldVal == null || newVal == null)
                {
                    // ✅ One side is null — log directly
                    AddChangeLog(
                        $"{parentField}.{prop.Name}",
                        ConvertValueToString(oldVal),
                        ConvertValueToString(newVal),
                        ref changeLog,
                        reference,
                        entryType);
                }
                else if (IsSimpleType(prop.PropertyType))
                {
                    // ✅ Simple property — log directly
                    AddChangeLog(
                        $"{parentField}.{prop.Name}",
                        ConvertValueToString(oldVal),
                        ConvertValueToString(newVal),
                        ref changeLog,
                        reference,
                        entryType);
                }
                else if (oldVal is System.Collections.IEnumerable oldEnumerable &&
                         newVal is System.Collections.IEnumerable newEnumerable &&
                         prop.PropertyType != typeof(string))
                {
                    // ✅ List property — compare as list
                    CompareLists(
                        oldEnumerable.Cast<object?>().ToList(),
                        newEnumerable.Cast<object?>().ToList(),
                        $"{parentField}.{prop.Name}",
                        ref changeLog,
                        reference,
                        entryType);
                }
                else
                {
                    // ✅ Complex nested object — recurse
                    CompareObjects(
                        oldVal,
                        newVal,
                        $"{parentField}.{prop.Name}",
                        ref changeLog,
                        reference,
                        entryType);
                }
            }
        }

        // ---------------- HELPERS ----------------

        private static void AddChangeLog(
            string fieldName,
            string? oldValue,
            string? newValue,
            ref ChangeLog changeLog,
            string? reference,
            string? entryType)
        {
            changeLog.Details.Add(new ChangeLogDetail
            {
                VariableName = fieldName,
                OldValue = oldValue,
                NewValue = newValue,
                Type = Common.ChangeLogType.UPDATE,
                Reference = reference,
                EntryType = entryType
            });
        }

        public static void CompareComplaintTypes(ICollection<BasicMaintenance> oldTypes, ICollection<BasicMaintenance> newTypes, ref ChangeLog changeLog, string? reference, string? entryType)
        {
            var addedTypes = newTypes
                .Where(newType => !oldTypes.Any(oldType => oldType.Id == newType.Id))
                .ToList();

            var removedTypes = oldTypes
                .Where(oldType => !newTypes.Any(newType => newType.Id == oldType.Id))
                .ToList();

            foreach (var type in addedTypes)
            {
                changeLog.Details.Add(new ChangeLogDetail
                {
                    VariableName = "ComplaintTypes",
                    OldValue = null,
                    NewValue = type.Description ?? type.Name,
                    Type = Common.ChangeLogType.UPDATE,
                    Reference = reference,
                    EntryType = entryType
                });
            }

            foreach (var type in removedTypes)
            {
                changeLog.Details.Add(new ChangeLogDetail
                {
                    VariableName = "ComplaintTypes",
                    OldValue = type.Description ?? type.Name,
                    NewValue = null,
                    Type = Common.ChangeLogType.UPDATE,
                    Reference = reference,
                    EntryType = entryType
                });
            }
        }
    
        private static T? ToPakistanTime<T>(T? value)
        {
            if (value is DateTime dt && dt.Kind == DateTimeKind.Utc)
            {
                var pakistanTime = dt.AddHours(_DateTime.GetUTCOffset());

                if (pakistanTime.TimeOfDay == TimeSpan.Zero)
                    return (T)(object)DateTime.SpecifyKind(pakistanTime, DateTimeKind.Unspecified);
            }

            return value;
        }

        private static bool AreObjectsEqual<T>(T? obj1, T? obj2)
        {
            if (obj1 == null && obj2 == null) return true;
            if (obj1 == null || obj2 == null) return false;

            if (IsSimpleType(typeof(T)))
                return Equals(obj1, obj2);

            return JsonSerializer.Serialize(obj1) == JsonSerializer.Serialize(obj2);
        }

        private static string? ConvertValueToString(object? value)
        {
            if (value == null) return null;
            if (value is int i) return i.ToString("N0");
            if (value is double d) return d.ToString("N2");
            if (value is decimal dec) return dec.ToString("N2");
            if (value is DateTime dt) return ConvertDateToString(dt);
            return value.ToString();
        }

        // Stored dates are UTC (same as the reports), so show them in Pakistan time; a date-only value shows just the date.
        private static string ConvertDateToString(DateTime value)
        {
            // Already on the Pakistan date (a date pick)
            if (value.TimeOfDay == TimeSpan.Zero)
                return value.ToString("dd/MM/yyyy");

            // The digits are UTC whatever the Kind says: the database reads them back unchanged but marked Local
            var pakistanTime = value.AddHours(_DateTime.GetUTCOffset());

            // A date pick saved before the fix (Pakistan midnight stored as UTC 19:00)
            if (pakistanTime.TimeOfDay == TimeSpan.Zero)
                return pakistanTime.ToString("dd/MM/yyyy");

            return pakistanTime.ToString("dd/MM/yyyy hh:mm tt");
        }

        private static bool IsSimpleType(System.Type type)
        {
            // ✅ Unwrap nullable types e.g. int? → int
            var underlying = Nullable.GetUnderlyingType(type) ?? type;

            return underlying.IsPrimitive ||
                   underlying.IsEnum ||
                   underlying == typeof(string) ||
                   underlying == typeof(DateTime) ||
                   underlying == typeof(decimal) ||
                   underlying == typeof(Guid);
        }
    }
}
