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

namespace TimerDemo
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        TimeSpan _time;
        DispatcherTimer _timer;
        public MainWindow()
        {
            InitializeComponent();
            _time = TimeSpan.Zero;

            _timer = new DispatcherTimer();
            _timer.Interval = TimeSpan.FromSeconds(1);
            _timer.Tick += Timer_Tick!;
        }

        private void Start_Click(object sender, RoutedEventArgs e)
        {

            _timer.Start();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            _time = _time.Add(TimeSpan.FromSeconds(1));
            txtTimer.Text = _time.ToString(@"hh\:mm\:ss");
        }

        private void Pause_Click(object sender, RoutedEventArgs e)
        {
            _timer.Stop();
        }

        private void Reset_Click(object sender, RoutedEventArgs e)
        {
            _timer.Stop();
            _time = TimeSpan.Zero;
            txtTimer.Text = _time.ToString(@"hh\:mm\:ss");

        }
    }
}