using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


    using System;
    using System.Threading;

    namespace HumidifierSimulator
    {
        // Перечисление возможных состояний увлажнителя
        public enum HumidifierState
        {
            Off,       // Выключен
            Idle,      // Ожидание (готов к работе)
            Humidifying, // Увлажнение
            Pause,     // Пауза
            OutOfWater,  // Нет воды
            Error      // Ошибка
        }

        // Класс, представляющий данные датчика
        public class SensorData
        {
            public double Temperature { get; set; } // Температура в градусах Цельсия
            public double Humidity { get; set; }    // Влажность в процентах (от 0 до 100)
            public int WaterLevel { get; set; }      // Уровень воды в процентах (от 0 до 100)

            public override string ToString()
            {
                return $"Temperature: {Temperature:F1}°C, Humidity: {Humidity:F1}%, Water Level: {WaterLevel}%";
            }
        }

        // Класс, имитирующий работу увлажнителя
        public class Humidifier
        {
            private HumidifierState _state;
            private double _targetHumidity;  // Целевая влажность
            public SensorData _sensorData;
            private bool _isRunning; // Флаг, показывающий, работает ли основной цикл

            // Константы
            private const int MinWaterLevel = 10;  // Минимальный уровень воды для работы
            private const double MaxHumidity = 90;   // Максимальная влажность, которую можно достичь
            private const double HumidityIncreaseRate = 1.5; // Процент повышения влажности в секунду
            private const double HumidityDecreaseRate = 0.5; // Процент снижения влажности в секунду

            // События для уведомления об изменениях
            public event EventHandler<HumidifierState> StateChanged;
            public event EventHandler<SensorData> SensorDataUpdated;

            public Humidifier()
            {
                _state = HumidifierState.Off;
                _targetHumidity = 60; // Значение по умолчанию
                _sensorData = new SensorData { Temperature = 22, Humidity = 40, WaterLevel = 100 };
                _isRunning = false;
            }

            public HumidifierState State
            {
                get { return _state; }
                private set
                {
                    if (_state != value)
                    {
                        _state = value;
                        OnStateChanged(value);
                    }
                }
            }

            public double TargetHumidity
            {
                get { return _targetHumidity; }
                set
                {
                    _targetHumidity = Math.Clamp(value, 0, MaxHumidity); // Ensure value is within valid range
                }
            }


            // Методы управления увлажнителем
            public void Start()
            {
                if (_state == HumidifierState.Off)
                {
                    State = HumidifierState.Idle;
                    _isRunning = true;
                    StartMainLoop();
                }
                else
                {
                    Console.WriteLine("Humidifier is already running.");
                }
            }

            public void Stop()
            {
                if (_state != HumidifierState.Off)
                {
                    _isRunning = false;
                    State = HumidifierState.Off;
                    Console.WriteLine("Humidifier stopped.");
                }
            }

            public void Pause()
            {
                if (_state == HumidifierState.Humidifying)
                {
                    State = HumidifierState.Pause;
                    Console.WriteLine("Humidifier paused.");
                }
                else
                {
                    Console.WriteLine("Humidifier cannot be paused in the current state.");
                }
            }

            public void Resume()
            {
                if (_state == HumidifierState.Pause)
                {
                    State = HumidifierState.Humidifying; // Или Idle, в зависимости от логики
                    Console.WriteLine("Humidifier resumed.");
                }
                else
                {
                    Console.WriteLine("Humidifier cannot be resumed in the current state.");
                }
            }


            // Имитация получения данных от датчиков
            public void UpdateSensorData(SensorData newData)
            {
                _sensorData = newData;
                OnSensorDataUpdated(_sensorData);

                // Проверка уровня воды
                if (_sensorData.WaterLevel < MinWaterLevel)
                {
                    if (_state != HumidifierState.OutOfWater && _state != HumidifierState.Off)
                        State = HumidifierState.OutOfWater;
                }
                else if (_state == HumidifierState.OutOfWater)
                {
                    State = HumidifierState.Idle; // Возвращаемся в режим ожидания после долива воды
                }
            }


            // Основной цикл работы увлажнителя
            private async void StartMainLoop()
            {
                while (_isRunning)
                {
                    // Логика работы увлажнителя в зависимости от состояния
                    switch (_state)
                    {
                        case HumidifierState.Idle:
                            if (_sensorData.WaterLevel >= MinWaterLevel && _sensorData.Humidity < _targetHumidity)
                            {
                                State = HumidifierState.Humidifying;
                                Console.WriteLine("Starting humidifying...");
                            }
                            break;

                        case HumidifierState.Humidifying:
                            if (_sensorData.WaterLevel < MinWaterLevel)
                            {
                                State = HumidifierState.OutOfWater;
                                Console.WriteLine("Out of water!");
                            }
                            else if (_sensorData.Humidity >= _targetHumidity)
                            {
                                State = HumidifierState.Idle;
                                Console.WriteLine("Target humidity reached.  Going to Idle.");
                            }
                            else
                            {
                                // Увлажнение
                                _sensorData.Humidity = Math.Min(_sensorData.Humidity + HumidityIncreaseRate, MaxHumidity);
                                _sensorData.WaterLevel = Math.Max(_sensorData.WaterLevel - 1, 0); // Уменьшаем уровень воды
                                OnSensorDataUpdated(_sensorData);
                                Console.WriteLine($"Humidifying...  {_sensorData}");
                            }
                            break;

                        case HumidifierState.OutOfWater:
                            // Ожидание пополнения воды.  В реальной системе может быть логика оповещения пользователя
                            Console.WriteLine("Waiting for water refill...");
                            break;

                        case HumidifierState.Pause:
                            // Ничего не делаем в режиме паузы.
                            break;

                        case HumidifierState.Error:
                            // Обработка ошибки (например, вывод сообщения)
                            Console.WriteLine("An error occurred. Please check the device.");
                            break;
                    }

                    // Небольшая задержка для имитации реального времени
                    await Task.Delay(1000); // Используйте Task.Delay для асинхронной задержки.
                }
            }



            // Методы для вызова событий
            protected virtual void OnStateChanged(HumidifierState newState)
            {
                StateChanged?.Invoke(this, newState);
            }

            protected virtual void OnSensorDataUpdated(SensorData data)
            {
                SensorDataUpdated?.Invoke(this, data);
            }
        }

        // Пример использования
       
    }
