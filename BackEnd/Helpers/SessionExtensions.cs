using System.Text.Json;
using Microsoft.EntityFrameworkCore;

namespace Assigment.Helpers
{
    
    public static class SessionExtensions
    {
        // PHẢI là static method, và tham số đầu có từ khóa this ISession
        public static void SetObject<T>(this ISession session, string key, T value)
        {
            var json = JsonSerializer.Serialize(value);
            session.SetString(key, json);
        }

        public static T? GetObject<T>(this ISession session, string key)
        {
            var json = session.GetString(key);
            if (string.IsNullOrEmpty(json)) return default;

            return JsonSerializer.Deserialize<T>(json);
        }
    }
}
