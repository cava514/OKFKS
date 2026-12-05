using System.Net.Http;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace LabWork14Client
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void SendMessageForAESButton_Click(object sender, RoutedEventArgs e)
        {
            Send(AesEncryption.Encrypt(MessageForAESTextBox.Text));
        }

        private void SendMessageForRSAButton_Click(object sender, RoutedEventArgs e)
        {
            RSA rSA = RSA.Create();
            RSAParameters rSAParameters = rSA.ExportParameters(false);
            Send(RsaEncryption.Encrypt(MessageForRSATextBox.Text, rSAParameters));
        }

        private void SendMessageButton_Click(object sender, RoutedEventArgs e)
        {

        }

        private void TaskButton_Click(object sender, RoutedEventArgs e)
        {

        }

        public async void Send(string message)
        {
            using TcpClient tcpClient = new TcpClient();
            await tcpClient.ConnectAsync("127.0.0.1", 8888);

            // считыванием строку в массив байт
            byte[] requestData = Encoding.UTF8.GetBytes(message);
            // получаем NetworkStream для взаимодействия с сервером
            NetworkStream? stream = tcpClient.GetStream();
            // отправляем данные
            await stream.WriteAsync(requestData);
        }

        public async byte[] Recieve()
        {
            using TcpClient tcpClient = new TcpClient();
            await tcpClient.ConnectAsync("127.0.0.1", 8888);

            using NetworkStream stream = tcpClient.GetStream();

            // Получение ответа
            byte[] buffer = new byte[4096];
            int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
            string response = Encoding.UTF8.GetBytes(buffer, 0, bytesRead);
            return response;
        }
    }
}