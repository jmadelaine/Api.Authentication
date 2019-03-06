using System.Collections.Generic;
using System.Linq;
using Neo4j.Driver.V1;
using Newtonsoft.Json;

namespace Api.Authentication.Extensions
{
    public static class DatabaseExtensions
    {
        public static T CastRecordToObject<T> (this IReadOnlyDictionary<string, object> record)
        {
            return JsonConvert.DeserializeObject<T> (JsonConvert.SerializeObject (record));
        }

        public static IReadOnlyDictionary<string, object> GetOneRecord (this IStatementResult result)
        {
            if (result == null)
            {
                return null;
            }

            var records = result.ToList ();

            if (records.Count < 1)
            {
                return null;
            }

            return records[0].Values;
        }

        public static List<IReadOnlyDictionary<string, object>> GetAllRecords (this IStatementResult result)
        {
            if (result == null)
            {
                return new List<IReadOnlyDictionary<string, object>> ();
            }

            var records = result.ToList ();
            var values = new List<IReadOnlyDictionary<string, object>> ();

            foreach (var record in records)
            {
                values.Add (record.Values);
            }

            return values;
        }
    }
}