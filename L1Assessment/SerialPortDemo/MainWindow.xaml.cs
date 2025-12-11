using System.IO.Ports;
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

namespace SerialPortDemo
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        SerialPort _port;
        bool keepWriting;
        public MainWindow()
        {
            InitializeComponent();
        }

        private async void Connect_Click(object sender, RoutedEventArgs e)
        {
            var str = SerialPort.GetPortNames();
            if (str.Length == 0)
            {
                txtData.Text = "No serial ports found.";
                return;
            }

            _port = new SerialPort(str[0],9600);
            _port.DataReceived += Port_DataReceived;
            _port.Open();

            var count = 1;
            keepWriting = true;
            while(_port.IsOpen && keepWriting)
            {
                _port.WriteLine("Dummy data : " + count++);
                await Task.Delay(1000);
            }

        }
        private void Port_DataReceived(object sender,SerialDataReceivedEventArgs e)
        {
            try
            {
                string data = _port.ReadExisting();
                Dispatcher.Invoke(() => txtData.AppendText(data));
            }
            catch (Exception ex)
            {
                Dispatcher.Invoke(() => txtData.AppendText("Error : "+ ex.Message));

            }
        }
        private void Disconnect_Click(object sender, RoutedEventArgs e)
        {
            keepWriting = false;
            _port.Close();
            _port.Dispose();
        }
    }
}