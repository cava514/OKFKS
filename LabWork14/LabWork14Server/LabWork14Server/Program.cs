using LabWork14Server;
using System.Net;
using System.Net.Sockets;
using System.Text;

var tcpListener = new TcpListener(IPAddress.Any, 8888);

string key = string.Empty;

try
{
    while (true)
    {
        // Получаем подключение
        using TcpClient tcpClient = tcpListener.AcceptTcpClient();
        using NetworkStream stream = tcpClient.GetStream();

        // Буфер для входящих данных
        byte[] buffer = new byte[4096];
        int bytesRead;

        // Чтение данных от клиента
        while ((bytesRead = stream.Read(buffer, 0, buffer.Length)) > 0)
        {
            string message = Encoding.UTF8.GetString(buffer, 0, bytesRead);
            Console.WriteLine($"Получено от клиента: {message}");

            // Обработка и отправка ответа
            string response = ProcessMessage(message); // Ваша логика обработки
            byte responseBytes = Encoding.UTF8.GetBytes(response);
            await stream.WriteAsync(responseBytes, 0, responseBytes.Length);
            await stream.FlushAsync(); // Обязательно отправляем ответ
        }
    }
}
finally
{
    tcpListener.Stop();
}

try
{
    tcpListener.Start();    // запускаем сервер
    Console.WriteLine("Сервер запущен. Ожидание подключений... ");

    while (true)
    {
        // получаем подключение в виде TcpClient
        using var tcpClient = await tcpListener.AcceptTcpClientAsync();
        // получаем объект NetworkStream для взаимодействия с клиентом
        var stream = tcpClient.GetStream();
        // определяем буфер для получения данных
        byte[] responseData = new byte[1024];
        int bytes = 0; // количество считанных байтов
        var response = new StringBuilder(); // для склеивания данных в строку
        // считываем данные 
        do
        {
            bytes = await stream.ReadAsync(responseData);
            response.Append(Encoding.UTF8.GetString(responseData, 0, bytes));
        }
        while (bytes > 0);
        string? message = response.ToString();
        message = AesEncryption.Decrypt(message); // Дешифрование
        // выводим отправленные клиентом данные
        Console.WriteLine(message);
    }
}
catch (Exception ex)
{
    Console.WriteLine(ex.Message);
}
finally
{
    tcpListener.Stop(); // останавливаем сервер
}