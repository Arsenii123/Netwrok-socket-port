namespace Homework1
{
    using System.Net; // основний простір імен для роботи з мережевими адресами та протоколами
    using System.Net.Sockets; // простір імен для роботи з сокетами
    using System.Text; // простір імен для роботи з кодуваннями

    class Server
    {
        private const int MESSAGE_LENGTH = 512; // задає розмір буфера для отримання даних
        private const int SERVER_PORT = 27015; // вказує порт, на якому сервер прослуховуватиме підключення
        private const int PAUSE = 0; // задає паузу в мілісекундах для краси та зручності виведення повідомлень (можна сміливо прибрати)

        static void Main()
        {
            Console.Title = "SERVER";
            Console.InputEncoding = System.Text.Encoding.UTF8;
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            try
            {
                var ipAddress = IPAddress.Any; // отримує будь-яку доступну IP-адресу для прослуховування (означає, що сервер слухатиме на всіх інтерфейсах, наприклад, Wi-Fi, Ethernet
                var localEndPoint = new IPEndPoint(ipAddress, SERVER_PORT); // створює кінцеву точку (адресу та порт), до якої сервер буде прив’язаний

                var listener = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp); // створює сокет для використання TCP-з’єднання (потоковий сокет)
                listener.Bind(localEndPoint); // прив’язує сокет до вказаної адреси та порту

                listener.Listen(10); // починає прослуховування вхідних з’єднань, встановлюючи максимальну кількість з’єднань, що очікують (10), тобто сервер може мати до 10 клієнтів (з’єднань) у черзі на підключення

                var clientSocket = listener.Accept(); // очікує підключення клієнта та приймає його, повертаючи сокет для спілкування з клієнтом. є AcceptAsync(), щоб не блокувати потік

                while (true)
                {
                    var buffer = new byte[MESSAGE_LENGTH]; // створює буфер для зберігання отриманих даних
                    int bytesReceived = clientSocket.Receive(buffer); // отримує дані від клієнта та зберігає їх у буфер

                    if (bytesReceived > 0)
                    {
                        string message = Encoding.UTF8.GetString(buffer, 0, bytesReceived);
                        Console.WriteLine($"Процес клієнта надіслав повідомлення: {message}"); // виводить отримане повідомлення

                        string result = "Команда не розпізнана"; // Значение по умолчанию

                        if (message.Contains("погода"))
                        {
                            result = "https://open-meteo.com";
                        }
                        else if (message.Contains("час"))
                        {
                            result = TimeOnly.FromDateTime(DateTime.Now).ToString();
                        }
                        else if (message.Contains("дата"))
                        {
                            result = DateOnly.FromDateTime(DateTime.Now).ToString();
                        }
                        else if (message.Contains("євро"))
                        {
                            result = "50.48";
                        }
                        else if (message.Contains("біткоін"))
                        {
                            result = "2925833";
                        }
                        byte[] responseBytes = Encoding.UTF8.GetBytes(result); // перетворює відповідь у масив байтів
                        clientSocket.Send(responseBytes);
                    }
                    else if (bytesReceived == 0) // якщо клієнт закрив з’єднання (отримано 0 байтів)
                    {
                        Console.WriteLine("З’єднання закривається..."); // інформує про те, що з’єднання буде закрито
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Помилка при отриманні даних.");
                        break;
                    }
                }

                Console.WriteLine("Процес сервера завершує свою роботу!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Сталася помилка: {ex.Message}");
            }
        }
    }
}
