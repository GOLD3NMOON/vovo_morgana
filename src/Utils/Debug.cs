using System.Data.Common;

#pragma warning disable IDE0130
namespace vovo_morgana.Utils
{
    public class Debug()
    {
        static readonly string WARN_COLOR = "\x1b[38;5;208m";
        static readonly string INFO_COLOR = "\x1b[38;5;7m";
        static readonly string ERROR_COLOR = "\x1b[38;5;160m";
        static readonly string SUCCESS_COLOR = "\x1b[38;5;84m";
        static readonly string RESET_COLOR = "\x1b[0m";

        public static void Warn(object content)
        {
            Console.WriteLine(log("warn", content));
        }

        public static void Error(object content)
        {
            Console.WriteLine(log("error", content));
        }

        public static void Info(object content)
        {
            Console.WriteLine(log("info", content));

        }

        public static void Success(object content)
        {
            Console.WriteLine(log("success", content));
        }

        private static string log(string type, object content)
        {
            return type switch
            {
                "warn" => $"{GetFormattedTime()} {WARN_COLOR}WARN{RESET_COLOR} {content}",
                "info" => $"{GetFormattedTime()} {INFO_COLOR}INFO{RESET_COLOR} {content}",
                "error" => $"{GetFormattedTime()} {ERROR_COLOR}ERROR{RESET_COLOR} {content}",
                "success" => $"{GetFormattedTime()} {SUCCESS_COLOR}SUCCESS{RESET_COLOR} {content}",
                _ => $"{GetFormattedTime()} {WARN_COLOR}WARN{RESET_COLOR} {content}",
            };
        }

        private static string GetFormattedTime()
        {
            // Eu tenho o metodo, mas não implemento
            // ele retorna uma data dia / mes / ano
            // essa é minha também, mas eu fiquei com preguiça de adicionar dois caracteres
            DateTime time = DateTime.UtcNow.Date;

            return time.ToString("F");
        }

    }
}