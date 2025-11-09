using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;


using System.Windows.Threading; // Добавляем для доступа к Dispatcher

namespace AirConditioner
{
    public partial class MainWindow : Window
    {
        private HumidifierSimulator.Humidifier _humidifier; // Используем класс из первой части
        private DispatcherTimer _timer; // Таймер для периодического обновления UI (опционально)

        public MainWindow()
        {
            InitializeComponent();

            _humidifier = new HumidifierSimulator.Humidifier();
            _humidifier.StateChanged += Humidifier_StateChanged;
            _humidifier.SensorDataUpdated += Humidifier_SensorDataUpdated;

            // Опционально: Timer для периодического обновления, если нужно
            _timer = new DispatcherTimer();
            _timer.Interval = TimeSpan.FromSeconds(1); // Обновляем каждую секунду
            _timer.Tick += Timer_Tick;
            _timer.Start(); // Запускаем таймер (раскомментируйте, если нужно)

            UpdateUI(); // Первоначальное обновление UI
        }

        private void StartButton_Click(object sender, RoutedEventArgs e)
        {
            _humidifier.Start();
        }

        private void StopButton_Click(object sender, RoutedEventArgs e)
        {
            _humidifier.Stop();
        }

        private void PauseButton_Click(object sender, RoutedEventArgs e)
        {
            _humidifier.Pause();
        }

        private void ResumeButton_Click(object sender, RoutedEventArgs e)
        {
            _humidifier.Resume();
        }

        private void UpdateSensorDataButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                double temperature = double.Parse(TemperatureTextBox.Text);
                double humidity = double.Parse(HumidityTextBox.Text);
                int waterLevel = int.Parse(WaterLevelTextBox.Text);
                double targetHumidity = double.Parse(TargetHumidityTextBox.Text);

                // Set target humidity before sensor data so the humidifier reacts properly
                _humidifier.TargetHumidity = targetHumidity;

                HumidifierSimulator.SensorData newData = new HumidifierSimulator.SensorData
                {
                    Temperature = temperature,
                    Humidity = humidity,
                    WaterLevel = waterLevel
                };
                _humidifier.UpdateSensorData(newData);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error parsing sensor {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Humidifier_StateChanged(object sender, HumidifierSimulator.HumidifierState e)
        {
            // Обновляем UI из потока UI с помощью Dispatcher
            Dispatcher.Invoke(() =>
            {
                UpdateUI();
            });
        }

        private void Humidifier_SensorDataUpdated(object sender, HumidifierSimulator.SensorData e)
        {
            // Обновляем UI из потока UI с помощью Dispatcher
            Dispatcher.Invoke(() =>
            {
                UpdateUI();
            });
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            UpdateUI(); // Периодическое обновление UI
        }

        private void UpdateUI()
        {
            // Обновляем поля UI на основе текущего состояния увлажнителя.
            StatusTextBox.Text = $"State: {_humidifier.State}\n" +
                                 $"Temperature: {_humidifier._sensorData.Temperature}°C\n" +
                                 $"Humidity: {_humidifier._sensorData.Humidity}%\n" +
                                 $"Water Level: {_humidifier._sensorData.WaterLevel}%\n" +
                                 $"Target Humidity: {_humidifier.TargetHumidity}%";
        }
    }
}