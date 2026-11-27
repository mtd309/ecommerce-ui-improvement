using Newtonsoft.Json;

namespace _31241021982_MaiThiThuyDuyen.Extension;

public static class SessionExtensions
{
    public static void SetObject<T>(this ISession session, string key, T value)
        => session.SetString(key, JsonConvert.SerializeObject(value,
            new JsonSerializerSettings { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }));

    public static T GetObject<T>(this ISession session, string key)
    {
        var value = session.GetString(key);
        return value == null ? Activator.CreateInstance<T>() : JsonConvert.DeserializeObject<T>(value);
    }
}
