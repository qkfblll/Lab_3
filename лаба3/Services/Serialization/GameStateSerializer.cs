using System;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text;
using лаба3.Core.Abilities.Abilities;
using лаба3.Core.Board;
using лаба3.Core.GameState;
using лаба3.Core.Models;

namespace лаба3.Services.Serialization
{
    /// <summary>
    /// Сервис для сериализации и десериализации состояния игры
    /// </summary>
    public class GameStateSerializer
    {
        private readonly DataContractJsonSerializer _serializer;

        public GameStateSerializer()
        {
            var settings = new DataContractJsonSerializerSettings
            {
                UseSimpleDictionaryFormat = true,
                KnownTypes = new Type[]
                {
                    typeof(GameBoard),
                    typeof(Unit),
                    typeof(Position),
                    typeof(UnitPlacement),
                    typeof(FireballAbility),
                    typeof(HealAbility),
                    typeof(RegenerationAbility),
                    typeof(BloodFuryAbility)
                }
            };

            _serializer = new DataContractJsonSerializer(typeof(GameState), settings);
        }

        /// <summary>
        /// Сохраняет состояние игры в файл
        /// </summary>
        public void SaveToFile(GameState gameState, string filePath)
        {
            if (gameState == null)
                throw new ArgumentNullException(nameof(gameState));

            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("Путь к файлу не может быть пустым", nameof(filePath));

            try
            {
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    _serializer.WriteObject(stream, gameState);
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Ошибка при сохранении состояния игры: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Загружает состояние игры из файла
        /// </summary>
        public GameState LoadFromFile(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("Путь к файлу не может быть пустым", nameof(filePath));

            if (!File.Exists(filePath))
                throw new FileNotFoundException($"Файл не найден: {filePath}");

            try
            {
                using (var stream = new FileStream(filePath, FileMode.Open))
                {
                    if (stream.Length == 0)
                        throw new InvalidOperationException("Файл сохранения пуст.");

                    var gameState = _serializer.ReadObject(stream) as GameState;
                    if (gameState == null)
                        throw new InvalidOperationException("Не удалось десериализовать состояние игры");

                    return gameState;
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Ошибка при загрузке состояния игры: {ex.Message}. Удалите поврежденный файл сохранения и попробуйте снова.", ex);
            }
        }

        /// <summary>
        /// Сериализует состояние игры в строку JSON
        /// </summary>
        public string SerializeToString(GameState gameState)
        {
            if (gameState == null)
                throw new ArgumentNullException(nameof(gameState));

            try
            {
                using (var stream = new MemoryStream())
                {
                    _serializer.WriteObject(stream, gameState);
                    return Encoding.UTF8.GetString(stream.ToArray());
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Ошибка при сериализации: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Десериализует состояние игры из строки JSON
        /// </summary>
        public GameState DeserializeFromString(string json)
        {
            if (string.IsNullOrWhiteSpace(json))
                throw new ArgumentException("JSON строка не может быть пустой", nameof(json));

            try
            {
                using (var stream = new MemoryStream(Encoding.UTF8.GetBytes(json)))
                {
                    var gameState = _serializer.ReadObject(stream) as GameState;
                    if (gameState == null)
                        throw new InvalidOperationException("Не удалось десериализовать состояние игры");

                    return gameState;
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Ошибка при десериализации: {ex.Message}", ex);
            }
        }
    }
}

