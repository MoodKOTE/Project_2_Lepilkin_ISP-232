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
using System.Windows.Threading;
using System.Drawing;

namespace Project_2_Lepilkin_ISP_232
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public int _counter = 0;
        public int _upgradeCounter = 0;
        public int _helperCounter = 0;
        private int goal = 10000;
        private DispatcherTimer _timer;
        private bool _isTimerStarted = false;

        public MainWindow()
        {
            InitializeComponent();
            _timer = new DispatcherTimer();
            _timer.Interval = TimeSpan.FromSeconds(1);
            _timer.Tick += Timer_Tick;
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            int autoIncrement = 2 * _helperCounter;
            _counter += autoIncrement;
            Text.Text = $"Ваш счет: {_counter}";

            CheckGoal();
        }

        public void BtnCounterClicked(object sender, RoutedEventArgs e)
        {
            _counter += 1;

            if (_upgradeCounter >= 1)
            {
                _counter += 1 * _upgradeCounter;
            }

            Text.Text = $"Ваш счет: {_counter}";

            CheckGoal();
        }

        public void BtnUpgradeClicked(object sender, RoutedEventArgs e)
        {
            int upgradeCost = 10 + (10 * _upgradeCounter);

            if (_counter < upgradeCost)
            {
                MessageBox.Show("Недостаточно очков!");
                return;
            }

            _counter -= upgradeCost;
            _upgradeCounter += 1;

            Text.Text = $"Ваш счет: {_counter}";
            BtnUpgrade.Content = $"Купить улучшение: {10 + (10 * _upgradeCounter)} очков";
            Upgr.Content = $"Кол-во улучшений: {_upgradeCounter}";

            CheckGoal();
        }

        public void BtnHelperClicked(object sender, RoutedEventArgs e)
        {
            int helperCost = 10 + (10 * _helperCounter * 2);
            if (_counter < helperCost)
            {
                MessageBox.Show("Недостаточно очков!");
                return;
            }

            _counter -= helperCost;
            _helperCounter += 1;

            Text.Text = $"Ваш счет: {_counter}";
            BtnHelper.Content = $"Купить помощника: {10 + (10 * _helperCounter * 2)} очков";

            if (!_isTimerStarted)
            {
                _timer.Start();
                _isTimerStarted = true;
            }
            Helper.Content = $"Кол-во помощников: {_helperCounter}";

            CheckGoal();
        }

        private void CheckGoal()
        {
            if (_counter >= goal)
            {
                MessageBox.Show($"Поздравляем! Вы достигли цели в {goal} очков!", "Победа!");

                ResetGame();
            }
        }

        private void ResetGame()
        {
            _counter = 0;
            _upgradeCounter = 0;
            _helperCounter = 0;

            _timer.Stop();
            _isTimerStarted = false;

            Text.Text = $"Ваш счет: {_counter}";
            BtnUpgrade.Content = $"Купить улучшение: 10 очков";
            BtnHelper.Content = $"Купить помощника: 10 очков";

        }
        
    }
}