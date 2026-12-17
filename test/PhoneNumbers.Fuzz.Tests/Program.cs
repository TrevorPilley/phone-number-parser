using SharpFuzz;

namespace PhoneNumbers.Fuzz.Tests
{
    public class Program
    {
        public static void Main(string[] args) =>
            Fuzzer.OutOfProcess.Run(stream =>
            {
                try
                {
                    using (var reader = new StreamReader(stream))
                    {
                        PhoneNumber.Parse(reader.ReadToEnd());
                    }
                }
                catch (ParseException) { }
            });
    }
}
