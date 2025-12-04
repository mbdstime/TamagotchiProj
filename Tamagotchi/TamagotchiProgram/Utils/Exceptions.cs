namespace Tamagotchi.TamagotchiProgram.Utils
{
    public class FileServiceException : Exception
    {
        public FileServiceException(string message, Exception inner)
            : base(message, inner) { }
    }

    public class RecordServiceException : Exception
    {
        public RecordServiceException(string message, Exception inner)
            : base(message, inner) { }
    }
}