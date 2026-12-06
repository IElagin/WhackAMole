using System;
using _Project.Develop.Runtime.Infrastructure.DataManagement.Serializer.Migrations;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace _Project.Develop.Runtime.Infrastructure.DataManagement.Serializer
{
    public sealed class JsonSaveSerializer : ISaveSerializer
    {
        private readonly ISaveMigrator _migrator;
        private readonly JsonSerializerSettings _settings = new JsonSerializerSettings
        {
            Formatting = Formatting.Indented,
        };

        public JsonSaveSerializer(ISaveMigrator migrator) => _migrator = migrator;

        public string Serialize<TData>(TData data) where TData : ISaveData
        {
            SaveFile file = new SaveFile
            {
                Version = _migrator.CurrentVersion<TData>(),
                Data = JObject.FromObject(data, JsonSerializer.Create(_settings)),
            };

            return JsonConvert.SerializeObject(file, _settings);
        }

        public TData Deserialize<TData>(string content) where TData : ISaveData
        {
            try
            {
                JObject file = JObject.Parse(content);
                JToken version = file["Version"];
                if (version?.Type != JTokenType.Integer)
                    throw new FormatException("Отсутствует целочисленная версия сохранения.");

                // Проверяем версию до чтения Data: в будущем может измениться и сама оболочка.
                int supported = _migrator.CurrentVersion<TData>();
                if (!int.TryParse(version.ToString(), out int number) || number > supported)
                    throw new IncompatibleSaveException(
                        $"Несовместимая версия сохранения {version}. Поддерживаются версии 1–{supported}.");

                if (number < 1 || file["Data"] is not JObject data)
                    throw new FormatException("Неверная версия или отсутствует секция Data.");

                _migrator.Migrate<TData>(data, number);
                TData result = data.ToObject<TData>(JsonSerializer.Create(_settings));
                result.Validate();
                return result;
            }
            catch (JsonException exception)
            {
                throw new FormatException(exception.Message, exception);
            }
        }

        private sealed class SaveFile
        {
            public int Version;
            public JObject Data;
        }
    }
}
